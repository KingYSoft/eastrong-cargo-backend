using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SjcEBooking.Application.Dashboard.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Dashboard
{
    public class DashboardApplication : SjcEBookingApplicationBase, IDashboardApplication
    {
        private readonly IRepositoryService _repositoryService;
        private readonly ISessionManager _sessionManager;

        public DashboardApplication(IRepositoryService repositoryService, ISessionManager sessionManager)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
        }

        public async Task<DashboardBookingAnalysisOutput> GetBookingAnalysis(string period, int months = 12)
        {
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk;
            var output = new DashboardBookingAnalysisOutput();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return output;
            }

            var query = BuildBookingQuery(orgHeaderPk);

            output.total_count = await query.CountAsync();
            output.draft_count = await CountStatus(query, "Draft");
            output.submit_count = await CountStatus(query, "Submit");
            output.release_count = await CountStatus(query, "Release");
            output.si_submit_count = await CountStatus(query, "SI_Submit");
            output.cancelled_count = await CountStatus(query, "Cancel");

            var today = DateTime.Today;
            output.daily_count = await query.CountAsync(x => x.CreationTime >= today);
            output.weekly_count = await query.CountAsync(x => x.CreationTime >= today.AddDays(-6));
            output.monthly_count = await query.CountAsync(x => x.CreationTime >= today.AddDays(-29));

            var analysisQuery = query;
            if (string.Equals(period, "last3Months", StringComparison.OrdinalIgnoreCase))
            {
                analysisQuery = analysisQuery.Where(x => x.CreationTime >= today.AddDays(-89));
            }
            else if (string.Equals(period, "thisYear", StringComparison.OrdinalIgnoreCase))
            {
                analysisQuery = analysisQuery.Where(x => x.CreationTime >= new DateTime(today.Year, 1, 1));
            }
            else if (string.Equals(period, "lastMonth", StringComparison.OrdinalIgnoreCase))
            {
                analysisQuery = analysisQuery.Where(x => x.CreationTime >= today.AddDays(-29));
            }

            var analysisBookingPks = await analysisQuery.Select(x => x.pk).ToListAsync();
            var consigneeNames = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => analysisBookingPks.Contains(x.add_parent_id)
                    && x.add_parent_table_code == "EBOOKING_BKG"
                    && x.add_address_type == "CONSIGNEE"
                    && x.add_is_active == 1)
                .Select(x => x.add_address_name)
                .ToListAsync();
            output.booking_analysis = consigneeNames
                .Select(x => string.IsNullOrWhiteSpace(x) ? "—" : x.Trim())
                .GroupBy(x => x, StringComparer.OrdinalIgnoreCase)
                .Select(x => new DashboardConsigneeAnalysisOutput
                {
                    consignee_name = x.Key,
                    count = x.Count(),
                })
                .OrderByDescending(x => x.count)
                .ToList();


            // Monthly volume 统计
            var monthCount = Math.Clamp(months, 1, 24);
            var currentMonth = new DateTime(today.Year, today.Month, 1);
            var startMonth = currentMonth.AddMonths(1 - monthCount);
            var endMonth = currentMonth.AddMonths(1);
            var volumeQuery = query
                .Where(x => x.CreationTime >= startMonth && x.CreationTime < endMonth);
            var volumeBookings = await volumeQuery
                .Select(x => new
                {
                    x.pk,
                    x.CreationTime,
                    x.bkg_actual_volume,
                })
                .ToListAsync();

            var volumeBookingPks = volumeBookings
                .Select(x => x.pk)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            var packingRows = volumeBookingPks.Count == 0
                ? new List<DashboardPackingVolumeDto>()
                : await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                    .Where(x => volumeBookingPks.Contains(x.pac_bkg) && x.pac_is_active == 1)
                    .Select(x => new DashboardPackingVolumeDto
                    {
                        pac_bkg = x.pac_bkg,
                        pac_container_type = x.pac_container_type,
                        pac_container_count = x.pac_container_count,
                    })
                    .ToListAsync();

            var containerTypes = await _repositoryService.ContainerTypeRepository.GetAllReadonly()
                .Where(x => x.is_active == 1)
                .Select(x => new
                {
                    x.code,
                    x.container_type,
                    x.teu,
                })
                .ToListAsync();
            var teuByType = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (var containerType in containerTypes)
            {
                var teu = containerType.teu ?? 0;
                if (!string.IsNullOrWhiteSpace(containerType.code))
                {
                    teuByType[containerType.code.Trim()] = teu;
                }

                if (!string.IsNullOrWhiteSpace(containerType.container_type))
                {
                    teuByType[containerType.container_type.Trim()] = teu;
                }
            }

            var monthRows = Enumerable.Range(0, monthCount)
                .Select(index => startMonth.AddMonths(index))
                .ToDictionary(
                    month => month.ToString("yyyy-MM"),
                    month => new DashboardMonthlyVolumeItemOutput
                    {
                        month = month.ToString("yyyy-MM"),
                        month_label = month.ToString("yyyy-MM"),
                    });
            var bookingMonthByPk = volumeBookings
                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                .ToDictionary(x => x.pk, x => x.CreationTime.ToString("yyyy-MM"));

            foreach (var booking in volumeBookings)
            {
                var monthKey = booking.CreationTime.ToString("yyyy-MM");
                if (!monthRows.TryGetValue(monthKey, out var row))
                {
                    continue;
                }

                row.booking_count++;
                row.cbm += booking.bkg_actual_volume ?? 0;
            }

            foreach (var packing in packingRows)
            {
                if (string.IsNullOrWhiteSpace(packing.pac_bkg)
                    || !bookingMonthByPk.TryGetValue(packing.pac_bkg, out var monthKey)
                    || !monthRows.TryGetValue(monthKey, out var row)
                    || string.IsNullOrWhiteSpace(packing.pac_container_type))
                {
                    continue;
                }

                if (teuByType.TryGetValue(packing.pac_container_type.Trim(), out var teu))
                {
                    row.teu += teu * (packing.pac_container_count ?? 0);
                }
            }

            output.year = today.Year;
            output.months = monthCount;
            output.monthly_items = monthRows.Values.ToList();
            output.total_booking_count = output.monthly_items.Sum(x => x.booking_count);
            output.total_volume_cbm = output.monthly_items.Sum(x => x.cbm);
            var ytdMonth = $"{today.Year:D4}-01";
            var ytdItems = output.monthly_items.Where(x => string.CompareOrdinal(x.month, ytdMonth) >= 0).ToList();
            output.total_ytd_teu = ytdItems.Sum(x => x.teu);
            output.total_ytd_volume_cbm = ytdItems.Sum(x => x.cbm);
            output.peak_teu = output.monthly_items.Count == 0 ? 0 : output.monthly_items.Max(x => x.teu);
            output.peak_month = output.monthly_items
                .Where(x => x.teu == output.peak_teu)
                .Select(x => x.month)
                .FirstOrDefault();
            output.average_monthly_teu = output.monthly_items.Count == 0
                ? 0
                : Math.Round(output.monthly_items.Sum(x => x.teu) / output.monthly_items.Count, 2);

            return output;
        }

        /// <summary>
        /// 查询当前组织最近创建的 Booking。
        /// </summary>
        public async Task<DashboardLatestBookingsOutput> GetLatestBookings(int maxResultCount = 10)
        {
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk;
            var output = new DashboardLatestBookingsOutput();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return output;
            }

            var query = BuildBookingQuery(orgHeaderPk);
            output.total_count = await query.CountAsync();
            output.items = await GetLatestBookingDtos(query, maxResultCount);
            return output;
        }

        /// <summary>
        /// 查询最近月份的 Booking、TEU 和 CBM 统计。
        /// </summary>
        public async Task<DashboardMonthlyVolumeOutput> GetMonthlyVolume(int months = 12)
        {
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk;
            var output = new DashboardMonthlyVolumeOutput();
            if (string.IsNullOrWhiteSpace(orgHeaderPk))
            {
                return output;
            }

            var monthCount = Math.Clamp(months, 1, 24);
            var today = DateTime.Today;
            var currentMonth = new DateTime(today.Year, today.Month, 1);
            var startMonth = currentMonth.AddMonths(1 - monthCount);
            var endMonth = currentMonth.AddMonths(1);
            var query = BuildBookingQuery(orgHeaderPk)
                .Where(x => x.CreationTime >= startMonth && x.CreationTime < endMonth);
            var bookings = await query
                .Select(x => new
                {
                    x.pk,
                    x.CreationTime,
                    x.bkg_actual_volume,
                })
                .ToListAsync();

            var bookingPks = bookings
                .Select(x => x.pk)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            var packingRows = bookingPks.Count == 0
                ? new List<DashboardPackingVolumeDto>()
                : await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                    .Where(x => bookingPks.Contains(x.pac_bkg) && x.pac_is_active == 1)
                    .Select(x => new DashboardPackingVolumeDto
                    {
                        pac_bkg = x.pac_bkg,
                        pac_container_type = x.pac_container_type,
                        pac_container_count = x.pac_container_count,
                    })
                    .ToListAsync();

            var containerTypes = await _repositoryService.ContainerTypeRepository.GetAllReadonly()
                .Where(x => x.is_active == 1)
                .Select(x => new
                {
                    x.code,
                    x.container_type,
                    x.teu,
                })
                .ToListAsync();
            var teuByType = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
            foreach (var containerType in containerTypes)
            {
                var teu = containerType.teu ?? 0;
                if (!string.IsNullOrWhiteSpace(containerType.code))
                {
                    teuByType[containerType.code.Trim()] = teu;
                }

                if (!string.IsNullOrWhiteSpace(containerType.container_type))
                {
                    teuByType[containerType.container_type.Trim()] = teu;
                }
            }

            var monthRows = Enumerable.Range(0, monthCount)
                .Select(index => startMonth.AddMonths(index))
                .ToDictionary(
                    month => month.ToString("yyyy-MM"),
                    month => new DashboardMonthlyVolumeItemOutput
                    {
                        month = month.ToString("yyyy-MM"),
                        month_label = month.ToString("yyyy-MM"),
                    });
            var bookingMonthByPk = bookings
                .Where(x => !string.IsNullOrWhiteSpace(x.pk))
                .ToDictionary(x => x.pk, x => x.CreationTime.ToString("yyyy-MM"));

            foreach (var booking in bookings)
            {
                var month = booking.CreationTime.ToString("yyyy-MM");
                if (!monthRows.TryGetValue(month, out var row))
                {
                    continue;
                }

                row.booking_count++;
                row.cbm += booking.bkg_actual_volume ?? 0;
            }

            foreach (var packing in packingRows)
            {
                if (string.IsNullOrWhiteSpace(packing.pac_bkg)
                    || !bookingMonthByPk.TryGetValue(packing.pac_bkg, out var month)
                    || !monthRows.TryGetValue(month, out var row)
                    || string.IsNullOrWhiteSpace(packing.pac_container_type))
                {
                    continue;
                }

                if (teuByType.TryGetValue(packing.pac_container_type.Trim(), out var teu))
                {
                    row.teu += teu * (packing.pac_container_count ?? 0);
                }
            }

            output.year = today.Year;
            output.months = monthCount;
            output.items = monthRows.Values.ToList();
            output.total_booking_count = output.items.Sum(x => x.booking_count);
            output.total_volume_cbm = output.items.Sum(x => x.cbm);
            var ytdMonth = $"{today.Year:D4}-01";
            var ytdItems = output.items.Where(x => string.CompareOrdinal(x.month, ytdMonth) >= 0).ToList();
            output.total_ytd_teu = ytdItems.Sum(x => x.teu);
            output.total_ytd_volume_cbm = ytdItems.Sum(x => x.cbm);
            output.peak_teu = output.items.Count == 0 ? 0 : output.items.Max(x => x.teu);
            output.peak_month = output.items
                .Where(x => x.teu == output.peak_teu)
                .Select(x => x.month)
                .FirstOrDefault();
            output.average_monthly_teu = output.items.Count == 0
                ? 0
                : Math.Round(output.items.Sum(x => x.teu) / output.items.Count, 2);
            return output;
        }

        /// <summary>
        /// 导出当前组织最近创建的 Booking。
        /// </summary>
        public async Task<byte[]> ExportLatestBookings(int maxResultCount = 10)
        {
            var output = await GetLatestBookings(maxResultCount);
            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Latest Bookings");
            var headers = new[]
            {
                "Date",
                "Booking No.",
                "Status",
                "Origin",
                "Destination",
                "Trans Mode",
                "Container Mode",
                "House Bill",
                "Shipper Name",
                "Consignee Name",
                "CRD",
                "ETD",
                "ETA",
                "Gross Weight",
                "CBM",
                "Freight Term",
                "Inco",
            };

            for (var index = 0; index < headers.Length; index++)
            {
                worksheet.Cells[1, index + 1].Value = headers[index];
            }

            using (var header = worksheet.Cells[1, 1, 1, headers.Length])
            {
                header.Style.Font.Name = "Aptos";
                header.Style.Font.Size = 10;
                header.Style.Font.Bold = true;
                header.Style.Font.Color.SetColor(System.Drawing.Color.White);
                header.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                header.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 102, 0));
                header.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                header.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
                header.Style.WrapText = true;
            }

            worksheet.Row(1).Height = 35;

            for (var rowIndex = 0; rowIndex < output.items.Count; rowIndex++)
            {
                var row = output.items[rowIndex];
                var excelRow = rowIndex + 2;
                worksheet.Cells[excelRow, 1].Value = row.CreationTime;
                worksheet.Cells[excelRow, 2].Value = row.bkg_consign_no;
                worksheet.Cells[excelRow, 3].Value = row.bkg_status;
                worksheet.Cells[excelRow, 4].Value = row.bkg_origin;
                worksheet.Cells[excelRow, 5].Value = row.bkg_destination;
                worksheet.Cells[excelRow, 6].Value = row.bkg_transport_mode;
                worksheet.Cells[excelRow, 7].Value = row.bkg_packing_mode;
                worksheet.Cells[excelRow, 8].Value = row.bkg_house_bill;
                worksheet.Cells[excelRow, 9].Value = row.shipper_name;
                worksheet.Cells[excelRow, 10].Value = row.consignee_name;
                worksheet.Cells[excelRow, 11].Value = row.bkg_cargo_ready;
                worksheet.Cells[excelRow, 12].Value = row.bkg_etd;
                worksheet.Cells[excelRow, 13].Value = row.bkg_eta;
                worksheet.Cells[excelRow, 14].Value = row.bkg_actual_weight;
                worksheet.Cells[excelRow, 15].Value = row.bkg_actual_volume;
                worksheet.Cells[excelRow, 16].Value = row.bkg_freight_terms;
                worksheet.Cells[excelRow, 17].Value = row.bkg_inco;
            }

            if (output.items.Count > 0)
            {
                var lastDataRow = output.items.Count + 1;
                foreach (var dateColumn in new[] { 1, 11, 12, 13 })
                {
                    worksheet.Cells[2, dateColumn, lastDataRow, dateColumn]
                        .Style.Numberformat.Format = "yyyy-mm-dd";
                }
            }

            worksheet.Cells[1, 1, Math.Max(output.items.Count + 1, 1), headers.Length].AutoFilter = true;
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        private IQueryable<DomainService.Share.Po.EBOOKING_BKG_BOOKING> BuildBookingQuery(string orgHeaderPk)
        {
            return _repositoryService.EbookingBkgBookingRepository.GetAllReadonly()
                .Where(x => x.bkg_org_header_pk == orgHeaderPk && x.bkg_is_cancelled == 0);
        }

        private async Task<List<SjcEBooking.Application.Po.Dto.EbookingBkgBookingDtoOutput>> GetLatestBookingDtos(
            IQueryable<DomainService.Share.Po.EBOOKING_BKG_BOOKING> query,
            int maxResultCount)
        {
            var take = Math.Clamp(maxResultCount, 1, 10);
            var latestBookings = await query
                .OrderByDescending(x => x.CreationTime)
                .ThenByDescending(x => x.Id)
                .Take(take)
                .ToListAsync();
            var dtos = ObjectMapper.Map<List<SjcEBooking.Application.Po.Dto.EbookingBkgBookingDtoOutput>>(latestBookings);
            var bookingPks = latestBookings
                .Select(x => x.pk)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct()
                .ToList();
            if (bookingPks.Count == 0)
            {
                return dtos;
            }

            var addressNames = await _repositoryService.AddJobAddressRepository.GetAllReadonly()
                .Where(x => bookingPks.Contains(x.add_parent_id)
                    && x.add_parent_table_code == "EBOOKING_BKG"
                    && x.add_is_active == 1
                    && (x.add_address_type == "SHIPPER" || x.add_address_type == "CONSIGNEE"))
                .Select(x => new
                {
                    x.add_parent_id,
                    x.add_address_type,
                    x.add_address_name,
                })
                .ToListAsync();
            var packingRows = await _repositoryService.PacJobPackingRepository.GetAllReadonly()
                .Where(x => bookingPks.Contains(x.pac_bkg) && x.pac_is_active == 1)
                .Select(x => new
                {
                    x.pac_bkg,
                    x.pac_container_type,
                    x.pac_container_count,
                })
                .ToListAsync();
            var docDataRows = await _repositoryService.EbookingJobDocDataRepository.GetAllReadonly()
                .Where(x => x.parent_table == "EBOOKING" && bookingPks.Contains(x.related_key))
                .Select(x => new
                {
                    x.related_key,
                    x.vessel_name,
                    x.voyage_number,
                })
                .ToListAsync();

            var shipperNames = addressNames
                .Where(x => x.add_address_type == "SHIPPER")
                .GroupBy(x => x.add_parent_id)
                .ToDictionary(x => x.Key, x => x.Select(a => a.add_address_name)
                    .FirstOrDefault(a => !string.IsNullOrWhiteSpace(a))?.Trim());
            var consigneeNames = addressNames
                .Where(x => x.add_address_type == "CONSIGNEE")
                .GroupBy(x => x.add_parent_id)
                .ToDictionary(x => x.Key, x => x.Select(a => a.add_address_name)
                    .FirstOrDefault(a => !string.IsNullOrWhiteSpace(a))?.Trim());
            var packingSummary = packingRows
                .Where(x => !string.IsNullOrWhiteSpace(x.pac_bkg))
                .GroupBy(x => x.pac_bkg)
                .ToDictionary(
                    x => x.Key,
                    x => new
                    {
                        container_count = x.Any(row => row.pac_container_count.HasValue)
                            ? x.Sum(row => row.pac_container_count ?? 0)
                            : (int?)null,
                        container_type = string.Join(", ", x
                            .Select(row => row.pac_container_type?.Trim())
                            .Where(type => !string.IsNullOrWhiteSpace(type))
                            .Distinct(StringComparer.OrdinalIgnoreCase)),
                        summary = x
                            .Where(row => !string.IsNullOrWhiteSpace(row.pac_container_type))
                            .Select(row => new SjcEBooking.Application.Po.Dto.EbookingBkgContainerSummaryDto
                            {
                                pac_container_type = row.pac_container_type,
                                pac_container_count = row.pac_container_count,
                            })
                            .ToList(),
                    });
            var docDataByBooking = docDataRows
                .Where(x => !string.IsNullOrWhiteSpace(x.related_key))
                .GroupBy(x => x.related_key)
                .ToDictionary(x => x.Key, x => x.First());

            foreach (var dto in dtos)
            {
                if (string.IsNullOrWhiteSpace(dto.pk))
                {
                    continue;
                }

                if (shipperNames.TryGetValue(dto.pk, out var shipperName))
                {
                    dto.shipper_name = shipperName;
                }

                if (consigneeNames.TryGetValue(dto.pk, out var consigneeName))
                {
                    dto.consignee_name = consigneeName;
                }

                if (packingSummary.TryGetValue(dto.pk, out var summary))
                {
                    dto.container_count = summary.container_count;
                    dto.container_type = string.IsNullOrWhiteSpace(summary.container_type)
                        ? null
                        : summary.container_type;
                    dto.container_summary = summary.summary;
                }

                if (docDataByBooking.TryGetValue(dto.pk, out var docData))
                {
                    dto.vessel_name = docData.vessel_name?.Trim();
                    dto.voyage_number = docData.voyage_number?.Trim();
                }
            }

            return dtos;
        }

        private static Task<int> CountStatus(
            IQueryable<DomainService.Share.Po.EBOOKING_BKG_BOOKING> query,
            string status)
        {
            return query.CountAsync(x => x.bkg_status == status);
        }

        private sealed class DashboardPackingVolumeDto
        {
            public string pac_bkg { get; set; }
            public string pac_container_type { get; set; }
            public int? pac_container_count { get; set; }
        }
    }
}
