using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SjcEBooking.Application.ArReport.Dto;
using SjcEBooking.DomainService.Authorization.Session;
using SjcEBooking.DomainService.Repositories;
using SjcEBooking.DomainService.Share.Po;

namespace SjcEBooking.Application.ArReport
{
    /// <summary>
    /// AR报表文件上传与识别服务
    /// 支持4种报表类型，每种类型只能上传一个文件
    /// </summary>
    public class ArReportApplication : SjcEBookingApplicationBase, IArReportApplication
    {
        private readonly IRepositoryService _repositoryService;
        private readonly ISessionManager _sessionManager;

        public ArReportApplication(IRepositoryService repositoryService, ISessionManager sessionManager)
        {
            _repositoryService = repositoryService;
            _sessionManager = sessionManager;
        }

        /// <summary>
        /// 支持的报表类型数量
        /// </summary>
        public const int MaxFiles = 4;

        /// <summary>
        /// 文件名 → 报表类型识别规则
        /// </summary>
        private static readonly Dictionary<string, (string report_type, string target_table)> FileNameRules =
            new Dictionary<string, (string, string)>(StringComparer.OrdinalIgnoreCase)
            {
                { "Main Details", ("main_details", "ar_profile") },
                { "Statement of Account", ("statement_of_account", "soa_record") },
                { "Outstanding AR", ("outstanding_ar", "ar_aging_summary") },
                { "Net AR&AP", ("net_ar_ap", "net_ar_ap_matching") },
                { "Net AR&AP Outstanding", ("net_ar_ap", "net_ar_ap_matching") },
            };

        /// <summary>
        /// Sheet名 → 配置Sheet识别（非数据Sheet）
        /// </summary>
        private static readonly HashSet<string> ConfigSheetNames =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Filter", "GroupBys", "Sort", "Optional Templates",
                "Charge Grouping Roll Up Setting",
                "MIC(Month Invoice) Date Setting",
                "Currency Exchange (CFX) Uplift"
            };

        public async Task<ArReportUploadOutput> UploadAndRecognize(
            List<ArReportFileInput> files,
            string week = null,
            int? import_year = null,
            int? import_week = null)
        {
            // 计算周期信息，优先级: week字符串 > import_year/import_week > 自动计算当前ISO周
            int year, weekNum;
            DateTime weekStartDate, weekEndDate;

            if (!string.IsNullOrEmpty(week))
            {
                // 解析 week 字符串，格式: "Week 51 (Dec 14 – Dec 20)"
                (year, weekNum, weekStartDate, weekEndDate) = ParseWeekString(week);
            }
            else if (import_year.HasValue && import_week.HasValue)
            {
                year = import_year.Value;
                weekNum = import_week.Value;
                weekStartDate = ISOWeek.ToDateTime(year, weekNum, DayOfWeek.Monday);
                weekEndDate = weekStartDate.AddDays(6);
            }
            else
            {
                var now = DateTime.UtcNow;
                weekNum = ISOWeek.GetWeekOfYear(now);
                year = ISOWeek.GetYear(now);
                weekStartDate = ISOWeek.ToDateTime(year, weekNum, DayOfWeek.Monday);
                weekEndDate = weekStartDate.AddDays(6);
            }

            // 生成导入批次号
            var importBatchNo = $"AR-{year}-W{weekNum:D2}-{DateTime.UtcNow:yyyyMMddHHmmss}";

            var output = new ArReportUploadOutput
            {
                total_files = files.Count,
                import_batch_no = importBatchNo,
                import_year = year,
                import_week = weekNum,
                week_start_date = weekStartDate,
                week_end_date = weekEndDate
            };

            var recognizedResults = new List<ArReportFileRecognizeOutput>();
            foreach (var file in files)
            {
                var result = await RecognizeSingleFile(file);
                recognizedResults.Add(result);
            }

            var typeGroups = recognizedResults
                .Where(r => r.is_recognized && r.report_type != "unknown")
                .GroupBy(r => r.report_type)
                .Where(g => g.Count() > 1)
                .ToList();

            if (typeGroups.Count > 0)
            {
                output.has_duplicate = true;
                var dupDescriptions = typeGroups.Select(g =>
                    $"Report type '{g.Key}' has {g.Count()} files: " +
                    string.Join(", ", g.Select(x => x.file_name)));
                output.duplicate_message = string.Join("; ", dupDescriptions);

                foreach (var group in typeGroups)
                {
                    foreach (var item in group)
                    {
                        item.is_duplicate = true;
                    }
                }
            }

            foreach (var result in recognizedResults)
            {
                output.results.Add(result);
                if (result.is_recognized && !result.is_duplicate)
                    output.recognized_files++;
                else
                    output.unrecognized_files++;
            }

            // 保存识别成功且非重复的数据到数据库
            await SaveImportDataAsync(output, recognizedResults);

            return output;
        }

        /// <summary>
        /// 解析 week 字符串，格式: "Week 51 (Dec 14 – Dec 20)"
        /// 返回: (year, weekNumber, weekStartDate, weekEndDate)
        /// </summary>
        private (int year, int weekNum, DateTime weekStart, DateTime weekEnd) ParseWeekString(string weekStr)
        {
            // 正则匹配: Week 51 (Dec 14 – Dec 20) 或 Week 51 (Dec 14 - Dec 20)
            var match = System.Text.RegularExpressions.Regex.Match(
                weekStr,
                @"Week\s+(\d+)\s*\(\s*(.+?)\s*[–\-]\s*(.+?)\s*\)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (!match.Success)
            {
                throw new ArgumentException(
                    $"Invalid week format: '{weekStr}'. Expected format: 'Week 51 (Dec 14 – Dec 20)'");
            }

            int weekNum = int.Parse(match.Groups[1].Value);
            string startDateStr = match.Groups[2].Value.Trim();
            string endDateStr = match.Groups[3].Value.Trim();

            // 解析 "Dec 14" 和 "Dec 20" 格式的日期
            var now = DateTime.UtcNow;
            int currentYear = now.Year;

            // 尝试解析开始日期
            if (!DateTime.TryParseExact(
                startDateStr + " " + currentYear,
                "MMM d yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime weekStart))
            {
                // 尝试其他格式
                weekStart = DateTime.ParseExact(
                    startDateStr + " " + currentYear,
                    "MMM dd yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);
            }

            // 尝试解析结束日期
            if (!DateTime.TryParseExact(
                endDateStr + " " + currentYear,
                "MMM d yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out DateTime weekEnd))
            {
                weekEnd = DateTime.ParseExact(
                    endDateStr + " " + currentYear,
                    "MMM dd yyyy",
                    System.Globalization.CultureInfo.InvariantCulture);
            }

            // 跨年处理: 如果开始日期月份是12月但解析出来的日期比当前日期早很多，
            // 或者结束日期月份是1月而开始日期月份是12月，需要调整年份
            if (weekStart.Month == 12 && now.Month <= 6)
            {
                // Dec 14 属于上一年
                weekStart = weekStart.AddYears(-1);
            }
            if (weekEnd.Month == 1 && weekStart.Month == 12)
            {
                // 结束日期属于下一年
                weekEnd = weekEnd.AddYears(1);
            }

            // 从 weekStart 推断 ISO year（ISO周可能跨年）
            int year = ISOWeek.GetYear(weekStart);

            return (year, weekNum, weekStart, weekEnd);
        }

        /// <summary>
        /// 分页查询上传历史记录
        /// </summary>
        public async Task<ArImportLogQueryOutput> QueryImportLog(ArImportLogQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArImportLogRepository.GetAllReadonly();

            if (input.import_year.HasValue)
                query = query.Where(x => x.import_year == input.import_year.Value);

            if (input.import_week.HasValue)
                query = query.Where(x => x.import_week == input.import_week.Value);

            if (!string.IsNullOrWhiteSpace(input.import_status))
                query = query.Where(x => x.import_status == input.import_status);

            if (!string.IsNullOrWhiteSpace(input.import_batch_no))
                query = query.Where(x => x.import_batch_no != null && x.import_batch_no.Contains(input.import_batch_no));

            var count = await query.CountAsync();

            var rows = await query
                .OrderByDescending(x => x.upload_date)
                .ThenByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new ArImportLogDto
                {
                    Id = x.Id,
                    pk = x.pk,
                    import_batch_no = x.import_batch_no,
                    import_year = x.import_year,
                    import_week = x.import_week,
                    upload_date = x.upload_date,
                    main_details_rows = x.main_details_rows,
                    statement_rows = x.statement_rows,
                    outstanding_ar_rows = x.outstanding_ar_rows,
                    net_ar_ap_rows = x.net_ar_ap_rows,
                    detail_rows = x.detail_rows,
                    operator_name = x.operator_name,
                    import_status = x.import_status,
                    error_message = x.error_message,
                    is_active = x.is_active,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            return new ArImportLogQueryOutput(count, rows);
        }

        /// <summary>
        /// 分页查询 AR_PROFILE 数据
        /// </summary>
        public async Task<ArProfileQueryOutput> QueryArProfile(ArProfileQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArProfileRepository.GetAllReadonly();

            if (!string.IsNullOrWhiteSpace(input.org_detail))
                query = query.Where(x => x.org_detail != null && x.org_detail.Contains(input.org_detail));

            if (!string.IsNullOrWhiteSpace(input.arp_std_terms))
                query = query.Where(x => x.arp_std_terms == input.arp_std_terms);

            if (!string.IsNullOrWhiteSpace(input.arp_credit_approved))
                query = query.Where(x => x.arp_credit_approved == input.arp_credit_approved);

            if (!string.IsNullOrWhiteSpace(input.arp_credit_on_hold))
                query = query.Where(x => x.arp_credit_on_hold == input.arp_credit_on_hold);

            var count = await query.CountAsync();

            var rows = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new ArProfileDto
                {
                    Id = x.Id,
                    pk = x.pk,
                    org_detail = x.org_detail,
                    org_header = x.org_header,
                    arp_unloco = x.arp_unloco,
                    arp_account_group = x.arp_account_group,
                    arp_account_relationship = x.arp_account_relationship,
                    arp_category = x.arp_category,
                    arp_pay_to_override = x.arp_pay_to_override,
                    arp_multi_currency_pay = x.arp_multi_currency_pay,
                    arp_tax = x.arp_tax,
                    arp_adjusted_credit_limit = x.arp_adjusted_credit_limit,
                    arp_use_settlement_group_limit = x.arp_use_settlement_group_limit,
                    arp_credit_approved = x.arp_credit_approved,
                    arp_credit_on_hold = x.arp_credit_on_hold,
                    arp_review_due = x.arp_review_due,
                    ar_settlement_group = x.ar_settlement_group,
                    ar_debtor_group = x.ar_debtor_group,
                    arp_std_terms = x.arp_std_terms,
                    arp_dsb_terms = x.arp_dsb_terms,
                    arp_dsb_as_std_under = x.arp_dsb_as_std_under,
                    arp_statement_pack = x.arp_statement_pack,
                    arp_whs_inwards = x.arp_whs_inwards,
                    arp_whs_out = x.arp_whs_out,
                    arp_whs_calc_method = x.arp_whs_calc_method,
                    arp_agreed_payment_method = x.arp_agreed_payment_method,
                    is_active = x.is_active,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            return new ArProfileQueryOutput(count, rows);
        }

        /// <summary>
        /// 分页查询 SOA_RECORD 数据
        /// </summary>
        public async Task<SoaRecordQueryOutput> QuerySoaRecord(SoaRecordQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.SoaRecordRepository.GetAllReadonly();

            if (!string.IsNullOrWhiteSpace(input.soa_account))
                query = query.Where(x => x.soa_account != null && x.soa_account.Contains(input.soa_account));

            if (!string.IsNullOrWhiteSpace(input.soa_currency))
                query = query.Where(x => x.soa_currency == input.soa_currency);

            if (!string.IsNullOrWhiteSpace(input.soa_status))
                query = query.Where(x => x.soa_status == input.soa_status);

            var count = await query.CountAsync();

            var rows = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new SoaRecordDto
                {
                    Id = x.Id,
                    pk = x.pk,
                    org_detail = x.org_detail,
                    org_header = x.org_header,
                    soa_account = x.soa_account,
                    soa_currency = x.soa_currency,
                    soa_date = x.soa_date,
                    soa_cutoff_date = x.soa_cutoff_date,
                    soa_std_terms = x.soa_std_terms,
                    soa_dsb_terms = x.soa_dsb_terms,
                    soa_total_balance = x.soa_total_balance,
                    soa_overdue_amount = x.soa_overdue_amount,
                    soa_page_count = x.soa_page_count,
                    soa_bank_swift = x.soa_bank_swift,
                    soa_bank_account = x.soa_bank_account,
                    soa_bank_name = x.soa_bank_name,
                    soa_bank_pay_ref = x.soa_bank_pay_ref,
                    soa_mail_payment_address = x.soa_mail_payment_address,
                    soa_status = x.soa_status,
                    sys_company = x.sys_company,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            return new SoaRecordQueryOutput(count, rows);
        }

        /// <summary>
        /// 分页查询 AR_AGING_SUMMARY 数据
        /// </summary>
        public async Task<ArAgingSummaryQueryOutput> QueryArAgingSummary(ArAgingSummaryQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArAgingSummaryRepository.GetAllReadonly();

            if (!string.IsNullOrWhiteSpace(input.aas_account_code))
                query = query.Where(x => x.aas_account_code != null && x.aas_account_code.Contains(input.aas_account_code));

            if (!string.IsNullOrWhiteSpace(input.aas_invoice_currency))
                query = query.Where(x => x.aas_invoice_currency == input.aas_invoice_currency);

            if (!string.IsNullOrWhiteSpace(input.aas_local_currency))
                query = query.Where(x => x.aas_local_currency == input.aas_local_currency);

            if (!string.IsNullOrWhiteSpace(input.aas_aging_method))
                query = query.Where(x => x.aas_aging_method == input.aas_aging_method);

            if (!string.IsNullOrWhiteSpace(input.aas_period))
                query = query.Where(x => x.aas_period == input.aas_period);

            var count = await query.CountAsync();

            var rows = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new ArAgingSummaryDto
                {
                    Id = x.Id,
                    pk = x.pk,
                    tth_pk = x.tth_pk,
                    org_detail = x.org_detail,
                    aas_account_code = x.aas_account_code,
                    aas_invoice_currency = x.aas_invoice_currency,
                    aas_local_currency = x.aas_local_currency,
                    aas_exchange_rate = x.aas_exchange_rate,
                    aas_aging_method = x.aas_aging_method,
                    aas_period = x.aas_period,
                    aas_invoice_amount = x.aas_invoice_amount,
                    aas_current_inv = x.aas_current_inv,
                    aas_1_period_inv = x.aas_1_period_inv,
                    aas_2_period_inv = x.aas_2_period_inv,
                    aas_3_period_inv = x.aas_3_period_inv,
                    aas_3plus_period_inv = x.aas_3plus_period_inv,
                    aas_not_due_inv = x.aas_not_due_inv,
                    aas_current_local = x.aas_current_local,
                    aas_1_period_local = x.aas_1_period_local,
                    aas_2_period_local = x.aas_2_period_local,
                    aas_3_period_local = x.aas_3_period_local,
                    aas_3plus_period_local = x.aas_3plus_period_local,
                    aas_not_due_local = x.aas_not_due_local,
                    aas_local_equivalent = x.aas_local_equivalent,
                    aas_overdue_inv = x.aas_overdue_inv,
                    aas_overdue_local = x.aas_overdue_local,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            return new ArAgingSummaryQueryOutput(count, rows);
        }

        /// <summary>
        /// 分页查询 NET_AR_AP_MATCHING 数据
        /// </summary>
        public async Task<NetArApMatchingQueryOutput> QueryNetArApMatching(NetArApMatchingQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.NetArApMatchingRepository.GetAllReadonly();

            if (!string.IsNullOrWhiteSpace(input.nam_ar_account))
                query = query.Where(x => x.nam_ar_account != null && x.nam_ar_account.Contains(input.nam_ar_account));

            if (!string.IsNullOrWhiteSpace(input.nam_ap_account))
                query = query.Where(x => x.nam_ap_account != null && x.nam_ap_account.Contains(input.nam_ap_account));

            if (!string.IsNullOrWhiteSpace(input.nam_currency))
                query = query.Where(x => x.nam_currency == input.nam_currency);

            if (!string.IsNullOrWhiteSpace(input.nam_match_status))
                query = query.Where(x => x.nam_match_status == input.nam_match_status);

            if (!string.IsNullOrWhiteSpace(input.nam_job_number))
                query = query.Where(x => x.nam_job_number != null && x.nam_job_number.Contains(input.nam_job_number));

            var count = await query.CountAsync();

            var rows = await query
                .OrderByDescending(x => x.Id)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .Select(x => new NetArApMatchingDto
                {
                    Id = x.Id,
                    pk = x.pk,
                    ar_tth_pk = x.ar_tth_pk,
                    ap_tth_pk = x.ap_tth_pk,
                    nam_ar_account = x.nam_ar_account,
                    nam_ap_account = x.nam_ap_account,
                    nam_currency = x.nam_currency,
                    nam_ar_invoice_amount = x.nam_ar_invoice_amount,
                    nam_ap_invoice_amount = x.nam_ap_invoice_amount,
                    nam_net_amount = x.nam_net_amount,
                    nam_ar_exchange_rate = x.nam_ar_exchange_rate,
                    nam_ap_exchange_rate = x.nam_ap_exchange_rate,
                    nam_ar_local_amount = x.nam_ar_local_amount,
                    nam_ap_local_amount = x.nam_ap_local_amount,
                    nam_net_local_amount = x.nam_net_local_amount,
                    nam_job_number = x.nam_job_number,
                    nam_house = x.nam_house,
                    nam_master = x.nam_master,
                    nam_transport_mode = x.nam_transport_mode,
                    nam_flight_vessel_voyage = x.nam_flight_vessel_voyage,
                    nam_match_status = x.nam_match_status,
                    nam_match_date = x.nam_match_date,
                    sys_company = x.sys_company,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            return new NetArApMatchingQueryOutput(count, rows);
        }

        /// <summary>
        /// 保存导入数据到数据库：先写 AR_IMPORT_LOG，再按报表类型写入对应目标表
        /// </summary>
        private async Task SaveImportDataAsync(
            ArReportUploadOutput output,
            List<ArReportFileRecognizeOutput> recognizedResults)
        {
            var session = await _sessionManager.UserSession();
            var operatorName = session?.full_name ?? session?.login_name ?? "";
            var orgHeaderPk = session?.org_header_pk ?? "";

            // 收集各报表类型的行数
            int? mainDetailsRows = null;
            int? statementRows = null;
            int? outstandingArRows = null;
            int? netArApRows = null;

            foreach (var result in recognizedResults)
            {
                if (!result.is_recognized || result.is_duplicate)
                    continue;

                var rowCount = result.sheets
                    .Where(s => !s.is_config_sheet)
                    .Sum(s => s.non_empty_row_count);

                switch (result.report_type)
                {
                    case "main_details":
                        mainDetailsRows = rowCount;
                        break;
                    case "statement_of_account":
                        statementRows = rowCount;
                        break;
                    case "outstanding_ar":
                        outstandingArRows = rowCount;
                        break;
                    case "net_ar_ap":
                        netArApRows = rowCount;
                        break;
                }
            }

            var detailRows = (mainDetailsRows ?? 0) + (statementRows ?? 0) +
                             (outstandingArRows ?? 0) + (netArApRows ?? 0);

            // 1. 保存 AR_IMPORT_LOG
            var importLog = new AR_IMPORT_LOG
            {
                pk = Guid.NewGuid().ToString(),
                import_batch_no = output.import_batch_no,
                import_year = output.import_year,
                import_week = output.import_week,
                upload_date = DateTime.UtcNow,
                main_details_rows = mainDetailsRows,
                statement_rows = statementRows,
                outstanding_ar_rows = outstandingArRows,
                net_ar_ap_rows = netArApRows,
                detail_rows = detailRows > 0 ? detailRows : (int?)null,
                operator_name = operatorName,
                import_status = "imported",
                is_active = 1,
                create_user = operatorName,
            };
            await _repositoryService.ArImportLogRepository.InsertAsync(importLog);

            // 2. 按报表类型保存数据到对应目标表
            foreach (var result in recognizedResults)
            {
                if (!result.is_recognized || result.is_duplicate)
                    continue;

                switch (result.report_type)
                {
                    case "main_details":
                        await SaveMainDetailsAsync(result, output, orgHeaderPk, operatorName);
                        break;
                    case "statement_of_account":
                        await SaveStatementOfAccountAsync(result, output, orgHeaderPk, operatorName);
                        break;
                    case "outstanding_ar":
                        await SaveOutstandingArAsync(result, output, orgHeaderPk, operatorName);
                        break;
                    case "net_ar_ap":
                        await SaveNetArApAsync(result, output, orgHeaderPk, operatorName);
                        break;
                }
            }

            await CurrentUnitOfWork.SaveChangesAsync();
        }

        /// <summary>
        /// 保存 Main Details 数据到 AR_PROFILE 表
        /// </summary>
        private async Task SaveMainDetailsAsync(
            ArReportFileRecognizeOutput result,
            ArReportUploadOutput output,
            string orgHeaderPk,
            string operatorName)
        {
            var dataSheet = result.sheets.FirstOrDefault(s =>
                s.sheet_name.IndexOf("Main Details", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !s.is_config_sheet);
            if (dataSheet == null || dataSheet.full_data.Count == 0)
                return;

            var summary = result.summary;
            var termsCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Std. Terms", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     h.Value.IndexOf("Terms", StringComparison.OrdinalIgnoreCase) >= 0);
            var accountCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Account", StringComparison.OrdinalIgnoreCase) >= 0);

            foreach (var row in dataSheet.full_data)
            {
                var entity = new AR_PROFILE
                {
                    pk = Guid.NewGuid().ToString(),
                    org_header = orgHeaderPk,
                    arp_std_terms = termsCol.Key > 0
                        ? row.GetValueOrDefault($"col_{termsCol.Key}")?.ToString()
                        : summary?.std_terms,
                    is_active = 1,
                    create_user = operatorName,
                };

                if (accountCol.Key > 0)
                {
                    var accountCode = row.GetValueOrDefault($"col_{accountCol.Key}")?.ToString();
                    entity.org_detail = accountCode;
                }

                await _repositoryService.ArProfileRepository.InsertAsync(entity);
            }
        }

        /// <summary>
        /// 保存 Statement of Account 数据到 SOA_RECORD 表
        /// </summary>
        private async Task SaveStatementOfAccountAsync(
            ArReportFileRecognizeOutput result,
            ArReportUploadOutput output,
            string orgHeaderPk,
            string operatorName)
        {
            var dataSheet = result.sheets.FirstOrDefault(s => !s.is_config_sheet);
            if (dataSheet == null || dataSheet.full_data.Count == 0)
                return;

            var summary = result.summary;

            var soaRecord = new SOA_RECORD
            {
                pk = Guid.NewGuid().ToString(),
                org_header = orgHeaderPk,
                soa_account = summary?.account_code,
                soa_currency = summary?.currency,
                soa_std_terms = summary?.std_terms,
                soa_total_balance = ParseDecimal(summary?.total_balance),
                soa_overdue_amount = ParseDecimal(summary?.overdue_amount),
                soa_bank_swift = summary?.bank_swift,
                soa_bank_account = summary?.bank_account,
                soa_bank_name = summary?.bank_name,
                soa_bank_pay_ref = summary?.pay_ref,
                soa_status = "imported",
                sys_company = orgHeaderPk,
                create_user = operatorName,
            };
            await _repositoryService.SoaRecordRepository.InsertAsync(soaRecord);
        }

        /// <summary>
        /// 保存 Outstanding AR 数据到 AR_AGING_SUMMARY 表
        /// </summary>
        private async Task SaveOutstandingArAsync(
            ArReportFileRecognizeOutput result,
            ArReportUploadOutput output,
            string orgHeaderPk,
            string operatorName)
        {
            var dataSheet = result.sheets.FirstOrDefault(s =>
                s.sheet_name.IndexOf("Outstanding AR", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !s.is_config_sheet);
            if (dataSheet == null || dataSheet.full_data.Count == 0)
                return;

            var summary = result.summary;

            var accountCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Account", StringComparison.OrdinalIgnoreCase) >= 0);
            var currencyCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Cur", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     h.Value.IndexOf("Currency", StringComparison.OrdinalIgnoreCase) >= 0);

            foreach (var row in dataSheet.full_data)
            {
                var allValues = string.Join(" ", row.Values.Select(v => v?.ToString() ?? ""));
                if (allValues.IndexOf("GRAND TOTAL", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    allValues.IndexOf("TOTAL", StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;

                var entity = new AR_AGING_SUMMARY
                {
                    pk = Guid.NewGuid().ToString(),
                    org_detail = orgHeaderPk,
                    aas_account_code = accountCol.Key > 0
                        ? row.GetValueOrDefault($"col_{accountCol.Key}")?.ToString()
                        : null,
                    aas_invoice_currency = currencyCol.Key > 0
                        ? row.GetValueOrDefault($"col_{currencyCol.Key}")?.ToString()
                        : summary?.local_currency,
                    aas_local_currency = summary?.local_currency,
                    aas_aging_method = "period",
                    create_user = operatorName,
                };

                await _repositoryService.ArAgingSummaryRepository.InsertAsync(entity);
            }
        }

        /// <summary>
        /// 保存 Net AR&AP 数据到 NET_AR_AP_MATCHING 表
        /// </summary>
        private async Task SaveNetArApAsync(
            ArReportFileRecognizeOutput result,
            ArReportUploadOutput output,
            string orgHeaderPk,
            string operatorName)
        {
            var dataSheet = result.sheets.FirstOrDefault(s =>
                s.sheet_name.IndexOf("Net AR", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !s.is_config_sheet);
            if (dataSheet == null || dataSheet.full_data.Count == 0)
                return;

            var summary = result.summary;

            var ledgerCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Lgr", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     h.Value.IndexOf("Ledger", StringComparison.OrdinalIgnoreCase) >= 0);
            var accountCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Account", StringComparison.OrdinalIgnoreCase) >= 0);
            var currencyCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Cur", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     h.Value.IndexOf("Currency", StringComparison.OrdinalIgnoreCase) >= 0);
            var invoiceAmountCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Invoice", StringComparison.OrdinalIgnoreCase) >= 0 &&
                     h.Value.IndexOf("Amount", StringComparison.OrdinalIgnoreCase) >= 0);
            var jobCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Job", StringComparison.OrdinalIgnoreCase) >= 0);

            foreach (var row in dataSheet.full_data)
            {
                var allValues = string.Join(" ", row.Values.Select(v => v?.ToString() ?? ""));
                if (allValues.IndexOf("GRAND TOTAL", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    allValues.IndexOf("TOTAL", StringComparison.OrdinalIgnoreCase) >= 0)
                    continue;

                var ledgerValue = ledgerCol.Key > 0
                    ? row.GetValueOrDefault($"col_{ledgerCol.Key}")?.ToString()
                    : null;

                var entity = new NET_AR_AP_MATCHING
                {
                    pk = Guid.NewGuid().ToString(),
                    nam_ar_account = ledgerValue != null && ledgerValue.Equals("AR", StringComparison.OrdinalIgnoreCase)
                        ? (accountCol.Key > 0 ? row.GetValueOrDefault($"col_{accountCol.Key}")?.ToString() : null)
                        : null,
                    nam_ap_account = ledgerValue != null && ledgerValue.Equals("AP", StringComparison.OrdinalIgnoreCase)
                        ? (accountCol.Key > 0 ? row.GetValueOrDefault($"col_{accountCol.Key}")?.ToString() : null)
                        : null,
                    nam_currency = currencyCol.Key > 0
                        ? row.GetValueOrDefault($"col_{currencyCol.Key}")?.ToString()
                        : summary?.local_currency,
                    nam_job_number = jobCol.Key > 0
                        ? row.GetValueOrDefault($"col_{jobCol.Key}")?.ToString()
                        : null,
                    nam_match_status = "imported",
                    sys_company = orgHeaderPk,
                    create_user = operatorName,
                };

                if (invoiceAmountCol.Key > 0)
                {
                    var invoiceAmount = ParseDecimal(
                        row.GetValueOrDefault($"col_{invoiceAmountCol.Key}")?.ToString());
                    if (ledgerValue != null && ledgerValue.Equals("AR", StringComparison.OrdinalIgnoreCase))
                        entity.nam_ar_invoice_amount = invoiceAmount;
                    else if (ledgerValue != null && ledgerValue.Equals("AP", StringComparison.OrdinalIgnoreCase))
                        entity.nam_ap_invoice_amount = invoiceAmount;
                }

                await _repositoryService.NetArApMatchingRepository.InsertAsync(entity);
            }
        }

        /// <summary>
        /// 解析字符串为 decimal?，失败返回 null
        /// </summary>
        private static decimal? ParseDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            var cleaned = value.Replace(",", "").Replace("$", "").Trim();
            if (decimal.TryParse(cleaned, out var result))
                return result;
            return null;
        }


        private Task<ArReportFileRecognizeOutput> RecognizeSingleFile(ArReportFileInput file)
        {
            var result = new ArReportFileRecognizeOutput
            {
                file_name = file.file_name
            };

            if (file.file_content == null || file.file_content.Length == 0)
            {
                result.error_message = "File content is empty.";
                return Task.FromResult(result);
            }

            var (report_type, target_table, reason) = RecognizeByFileName(file.file_name);
            result.report_type = report_type;
            result.target_table = target_table;
            result.recognize_reason = reason;

            try
            {
                using var stream = new MemoryStream(file.file_content);
                using var package = new ExcelPackage(stream);

                foreach (var worksheet in package.Workbook.Worksheets)
                {
                    var sheetOutput = ParseWorksheet(worksheet);
                    result.sheets.Add(sheetOutput);
                }

                if (!result.is_recognized && result.report_type == "unknown")
                {
                    var contentResult = RecognizeByContent(result.sheets);
                    if (contentResult != null)
                    {
                        result.report_type = contentResult.Value.report_type;
                        result.target_table = contentResult.Value.target_table;
                        result.recognize_reason = "Recognized by sheet content: " + contentResult.Value.reason;
                    }
                }

                result.is_recognized = result.report_type != "unknown";

                if (result.is_recognized)
                {
                    result.summary = ExtractSummary(result.report_type, result.sheets);
                }
            }
            catch (Exception ex)
            {
                result.error_message = "Failed to parse Excel: " + ex.Message;
            }

            return Task.FromResult(result);
        }

        private (string report_type, string target_table, string reason) RecognizeByFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return ("unknown", "", "File name is empty.");

            foreach (var rule in FileNameRules)
            {
                if (fileName.IndexOf(rule.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return (rule.Value.report_type, rule.Value.target_table,
                        $"File name contains '{rule.Key}'.");
                }
            }

            return ("unknown", "", "No matching file name pattern.");
        }

        private (string report_type, string target_table, string reason)? RecognizeByContent(
            List<ArReportSheetOutput> sheets)
        {
            if (sheets.Any(s => s.sheet_name.IndexOf("Main Details", StringComparison.OrdinalIgnoreCase) >= 0) &&
                sheets.Any(s => s.sheet_name.IndexOf("Charge Grouping", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return ("main_details", "ar_profile",
                    "Contains 'Main Details' and 'Charge Grouping' sheets.");
            }

            var soaSheet = sheets.FirstOrDefault(s =>
                s.preview_data.Any(row =>
                    row.Values.Any(v => v != null &&
                        v.ToString().IndexOf("STATEMENT OF ACCOUNT", StringComparison.OrdinalIgnoreCase) >= 0)));
            if (soaSheet != null)
            {
                return ("statement_of_account", "soa_record",
                    "Contains 'STATEMENT OF ACCOUNT' text in data.");
            }

            if (sheets.Any(s => s.sheet_name.IndexOf("Outstanding AR", StringComparison.OrdinalIgnoreCase) >= 0) ||
                sheets.Any(s => s.is_config_sheet &&
                    s.sheet_name.Equals("Filter", StringComparison.OrdinalIgnoreCase) &&
                    s.preview_data.Any(row => row.Values.Any(v => v != null &&
                        v.ToString().IndexOf("Aging", StringComparison.OrdinalIgnoreCase) >= 0))))
            {
                return ("outstanding_ar", "ar_aging_summary",
                    "Contains 'Outstanding AR' sheet or Aging filter.");
            }

            if (sheets.Any(s => s.sheet_name.IndexOf("Net AR", StringComparison.OrdinalIgnoreCase) >= 0) ||
                sheets.Any(s => s.sheet_name.IndexOf("Net AR&AP", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                return ("net_ar_ap", "net_ar_ap_matching",
                    "Contains 'Net AR&AP' sheet.");
            }

            return null;
        }

        /// <summary>
        /// 解析单个Worksheet，提取预览数据、完整数据、列头映射
        /// </summary>
        private ArReportSheetOutput ParseWorksheet(ExcelWorksheet worksheet)
        {
            var sheet = new ArReportSheetOutput
            {
                sheet_name = worksheet.Name,
                row_count = worksheet.Dimension?.Rows ?? 0,
                column_count = worksheet.Dimension?.Columns ?? 0,
                is_config_sheet = ConfigSheetNames.Contains(worksheet.Name)
            };

            var maxCols = Math.Min(worksheet.Dimension?.End.Column ?? 0, 70);
            var totalRows = worksheet.Dimension?.End.Row ?? 0;

            // 预览前30行数据
            var maxPreviewRows = Math.Min(30, totalRows);
            for (int row = 1; row <= maxPreviewRows; row++)
            {
                var rowData = new Dictionary<string, object>();
                for (int col = 1; col <= maxCols; col++)
                {
                    var cellValue = worksheet.Cells[row, col].Text;
                    if (!string.IsNullOrWhiteSpace(cellValue))
                    {
                        rowData[$"col_{col}"] = cellValue;
                    }
                }
                if (rowData.Count > 0)
                    sheet.preview_data.Add(rowData);
            }

            // 对于非配置Sheet，解析完整数据
            if (!sheet.is_config_sheet && totalRows > 0)
            {
                // 识别表头行：在前30行中找到包含最多已知列名关键词的行
                int headerRow = FindHeaderRow(worksheet, maxCols, totalRows);
                int dataStartRow = headerRow + 1;

                sheet.data_start_row = dataStartRow;

                // 提取列头映射
                for (int col = 1; col <= maxCols; col++)
                {
                    var headerValue = worksheet.Cells[headerRow, col].Text;
                    if (!string.IsNullOrWhiteSpace(headerValue))
                    {
                        sheet.column_headers[col] = headerValue;
                    }
                }

                // 解析完整数据行
                // 注意：full_data 的 key 使用 col_{N} 格式而非列头名，
                // 因为列头可能重复（如 Outstanding AR 有多个 "Current" 列），
                // 用列头名做 key 会导致数据覆盖丢失
                int nonEmptyCount = 0;
                for (int row = dataStartRow; row <= totalRows; row++)
                {
                    var rowData = new Dictionary<string, object>();
                    for (int col = 1; col <= maxCols; col++)
                    {
                        var cellValue = worksheet.Cells[row, col].Text;
                        if (!string.IsNullOrWhiteSpace(cellValue))
                        {
                            rowData[$"col_{col}"] = cellValue;
                        }
                    }
                    if (rowData.Count > 0)
                    {
                        sheet.full_data.Add(rowData);
                        nonEmptyCount++;
                    }
                }
                sheet.non_empty_row_count = nonEmptyCount;
            }

            return sheet;
        }

        /// <summary>
        /// 已知列名关键词，用于识别表头行
        /// </summary>
        private static readonly string[] KnownHeaderKeywords =
        {
            "Account", "Transaction", "Date", "Invoice", "Organization",
            "Type", "Currency", "Cur", "Balance", "Amount", "Total",
            "Description", "Due", "Lgr", "Ledger", "UNLOCO", "Terms",
            "ETD", "Exchange", "Local", "Aging", "Overdue", "Method",
            "Code", "Name", "Number", "Ref", "Credit", "Settlement",
            "WHS", "Calc", "Acct", "Grp", "Pay", "Job", "Agreed",
            "Invoiced", "POST", "NOT DUE", "Branch"
        };

        /// <summary>
        /// 在前30行中找到包含最多已知列名关键词的行作为表头行
        /// </summary>
        private int FindHeaderRow(ExcelWorksheet worksheet, int maxCols, int totalRows)
        {
            int bestRow = 1;
            int bestScore = 0;

            int searchRows = Math.Min(30, totalRows);
            for (int row = 1; row <= searchRows; row++)
            {
                int score = 0;
                for (int col = 1; col <= maxCols; col++)
                {
                    var cellText = worksheet.Cells[row, col].Text;
                    if (string.IsNullOrWhiteSpace(cellText)) continue;

                    foreach (var keyword in KnownHeaderKeywords)
                    {
                        if (cellText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            score++;
                            break;
                        }
                    }
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestRow = row;
                }
            }

            // 如果没有匹配到任何关键词，默认使用第1行
            return bestRow;
        }

        /// <summary>
        /// 按报表类型提取关键汇总信息
        /// </summary>
        private ArReportSummaryOutput ExtractSummary(string reportType, List<ArReportSheetOutput> sheets)
        {
            var summary = new ArReportSummaryOutput();

            switch (reportType)
            {
                case "main_details":
                    ExtractMainDetailsSummary(summary, sheets);
                    break;
                case "statement_of_account":
                    ExtractSoaSummary(summary, sheets);
                    break;
                case "outstanding_ar":
                    ExtractOutstandingArSummary(summary, sheets);
                    break;
                case "net_ar_ap":
                    ExtractNetArApSummary(summary, sheets);
                    break;
            }

            return summary;
        }

        private void ExtractMainDetailsSummary(ArReportSummaryOutput summary, List<ArReportSheetOutput> sheets)
        {
            var dataSheet = sheets.FirstOrDefault(s =>
                s.sheet_name.IndexOf("Main Details", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !s.is_config_sheet);
            if (dataSheet == null) return;

            foreach (var row in dataSheet.preview_data)
            {
                foreach (var val in row.Values)
                {
                    var text = val?.ToString() ?? "";
                    if (string.IsNullOrEmpty(summary.account_code) &&
                        text.Length >= 5 && text.Length <= 15 &&
                        text.All(c => char.IsUpper(c) || char.IsDigit(c)) &&
                        text.IndexOf("EASINT", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        summary.account_code = text;
                    }
                }
            }

            if (dataSheet.column_headers.Count > 0 && dataSheet.full_data.Count > 0)
            {
                var firstDataRow = dataSheet.full_data.FirstOrDefault();

                // 通过 column_headers 映射找到列号，再用 col_{N} 作为 key 查找
                var currencyCol = dataSheet.column_headers.FirstOrDefault(
                    h => h.Value.IndexOf("Cur", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         h.Value.IndexOf("Currency", StringComparison.OrdinalIgnoreCase) >= 0);
                if (currencyCol.Key > 0 && firstDataRow != null)
                {
                    var currencyKey = $"col_{currencyCol.Key}";
                    if (firstDataRow.ContainsKey(currencyKey))
                    {
                        summary.currency = firstDataRow[currencyKey]?.ToString();
                    }
                }

                var termsCol = dataSheet.column_headers.FirstOrDefault(
                    h => h.Value.IndexOf("Std. Terms", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         h.Value.IndexOf("Terms", StringComparison.OrdinalIgnoreCase) >= 0);
                if (termsCol.Key > 0 && firstDataRow != null)
                {
                    var termsKey = $"col_{termsCol.Key}";
                    if (firstDataRow.ContainsKey(termsKey))
                    {
                        summary.std_terms = firstDataRow[termsKey]?.ToString();
                    }
                }
            }

            summary.transaction_count = dataSheet.non_empty_row_count;
        }

        private void ExtractSoaSummary(ArReportSummaryOutput summary, List<ArReportSheetOutput> sheets)
        {
            var dataSheet = sheets.FirstOrDefault(s => !s.is_config_sheet);
            if (dataSheet == null) return;

            foreach (var row in dataSheet.preview_data)
            {
                foreach (var val in row.Values)
                {
                    var text = val?.ToString() ?? "";
                    if (string.IsNullOrEmpty(summary.account_code) &&
                        text.Length >= 5 && text.Length <= 15 &&
                        text.All(c => char.IsUpper(c) || char.IsDigit(c)) &&
                        text.IndexOf("EASINT", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        summary.account_code = text;
                    }
                }
            }

            // 从完整数据末尾搜索银行信息（银行信息总是在SOA文件末尾）
            // 只搜索最后20行，避免匹配到交易描述中的"银行"等关键词
            var lastRows = dataSheet.full_data.Skip(Math.Max(0, dataSheet.full_data.Count - 20)).ToList();
            foreach (var row in lastRows)
            {
                var rowAllText = string.Join(" ", row.Values.Select(v => v?.ToString() ?? ""));

                // SWIFT代码：行中包含"SWIFT"关键词时，从该行所有值中提取SWIFT代码格式
                if (string.IsNullOrEmpty(summary.bank_swift) &&
                    rowAllText.IndexOf("SWIFT", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // SWIFT代码格式：8或11位大写字母+数字（如BKCHCNBJ300）
                    var swiftMatch = System.Text.RegularExpressions.Regex.Match(
                        rowAllText, @"\b[A-Z]{8,11}\d*\b");
                    if (swiftMatch.Success)
                    {
                        summary.bank_swift = swiftMatch.Value;
                    }
                }

                // 银行账号：行中包含"Account"关键词时，优先选择纯数字串
                if (string.IsNullOrEmpty(summary.bank_account) &&
                    rowAllText.IndexOf("Account", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    foreach (var val in row.Values)
                    {
                        var text = val?.ToString() ?? "";
                        // 优先匹配纯数字串（银行账号通常是纯数字，如446859251712）
                        if (text.Length >= 8 && text.All(char.IsDigit))
                        {
                            summary.bank_account = text;
                            break;
                        }
                    }
                    // 如果没有纯数字串，再匹配数字为主的串（排除"Account"本身和公司名）
                    if (string.IsNullOrEmpty(summary.bank_account))
                    {
                        foreach (var val in row.Values)
                        {
                            var text = val?.ToString() ?? "";
                            if (text.Length >= 8 && text.Any(char.IsDigit) &&
                                !text.Equals("Account", StringComparison.OrdinalIgnoreCase) &&
                                // 排除包含字母+数字混合的长文本（如公司地址）
                                text.Count(char.IsDigit) >= text.Length / 2)
                            {
                                summary.bank_account = text;
                                break;
                            }
                        }
                    }
                }

                // 银行名称：行中包含"Bank"或"银行"关键词时，排除标题文本
                if (string.IsNullOrEmpty(summary.bank_name) &&
                    (rowAllText.IndexOf("Bank", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     rowAllText.IndexOf("银行", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    foreach (var val in row.Values)
                    {
                        var text = val?.ToString() ?? "";
                        // 排除 "Bank Payments To:" 这种标题文本，优先匹配实际银行名称
                        if ((text.IndexOf("Bank", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.IndexOf("银行", StringComparison.OrdinalIgnoreCase) >= 0) &&
                            text.Length > 4 &&
                            !text.StartsWith("Bank Payments", StringComparison.OrdinalIgnoreCase) &&
                            !text.Equals("Bank", StringComparison.OrdinalIgnoreCase) &&
                            !text.Equals("Bank Payments To:", StringComparison.OrdinalIgnoreCase))
                        {
                            summary.bank_name = text;
                            break;
                        }
                    }
                }

                // 付款参考：行中包含"Pay Ref"关键词时
                if (string.IsNullOrEmpty(summary.pay_ref) &&
                    rowAllText.IndexOf("Pay Ref", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    foreach (var val in row.Values)
                    {
                        var text = val?.ToString() ?? "";
                        if (!text.Equals("Pay Ref", StringComparison.OrdinalIgnoreCase) &&
                            !string.IsNullOrWhiteSpace(text))
                        {
                            summary.pay_ref = text;
                            break;
                        }
                    }
                }
            }

            // 从完整数据中查找总余额
            foreach (var row in dataSheet.full_data)
            {
                var allValues = string.Join(" ", row.Values.Select(v => v?.ToString() ?? ""));
                if (string.IsNullOrEmpty(summary.total_balance) &&
                    (allValues.IndexOf("Balance", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     allValues.IndexOf("Total", StringComparison.OrdinalIgnoreCase) >= 0))
                {
                    var rowHasBalance = row.Values.Any(v =>
                        (v?.ToString() ?? "").IndexOf("Balance", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        (v?.ToString() ?? "").IndexOf("Total", StringComparison.OrdinalIgnoreCase) >= 0);
                    if (rowHasBalance)
                    {
                        var allNumbers = System.Text.RegularExpressions.Regex.Matches(
                            allValues, @"[\d,]+\.?\d*");
                        decimal maxVal = 0;
                        foreach (System.Text.RegularExpressions.Match m in allNumbers)
                        {
                            if (decimal.TryParse(m.Value.Replace(",", ""), out var num) && num > maxVal)
                            {
                                maxVal = num;
                            }
                        }
                        if (maxVal > 0)
                        {
                            summary.total_balance = maxVal.ToString("N2");
                        }
                    }
                }
            }

            summary.transaction_count = dataSheet.non_empty_row_count;
        }

        private void ExtractOutstandingArSummary(ArReportSummaryOutput summary, List<ArReportSheetOutput> sheets)
        {
            var dataSheet = sheets.FirstOrDefault(s =>
                s.sheet_name.IndexOf("Outstanding AR", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !s.is_config_sheet);
            if (dataSheet == null) return;

            // 从完整数据中搜索 GRAND TOTAL 行
            foreach (var row in dataSheet.full_data)
            {
                var allValues = string.Join(" ", row.Values.Select(v => v?.ToString() ?? ""));
                if (allValues.IndexOf("GRAND TOTAL", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    var allNumbers = System.Text.RegularExpressions.Regex.Matches(
                        allValues, @"[\d,]+\.?\d*");
                    decimal maxVal = 0;
                    foreach (System.Text.RegularExpressions.Match m in allNumbers)
                    {
                        if (decimal.TryParse(m.Value.Replace(",", ""), out var num) && num > maxVal)
                        {
                            maxVal = num;
                        }
                    }
                    if (maxVal > 0)
                    {
                        summary.total_balance = maxVal.ToString("N2");
                    }
                    break;
                }
            }

            foreach (var row in dataSheet.preview_data)
            {
                foreach (var val in row.Values)
                {
                    var text = val?.ToString() ?? "";
                    if (string.IsNullOrEmpty(summary.local_currency) &&
                        (text.Equals("CNY", StringComparison.OrdinalIgnoreCase) ||
                         text.Equals("USD", StringComparison.OrdinalIgnoreCase) ||
                         text.Equals("EUR", StringComparison.OrdinalIgnoreCase)))
                    {
                        summary.local_currency = text;
                    }
                }
            }

            // 通过 column_headers 找到 "Account" 列号，再用 col_{N} 作为 key
            var accountColEntry = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Account", StringComparison.OrdinalIgnoreCase) >= 0);
            if (accountColEntry.Key > 0)
            {
                var accountKey = $"col_{accountColEntry.Key}";
                var accountSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var row in dataSheet.full_data)
                {
                    if (row.ContainsKey(accountKey))
                    {
                        var acctVal = row[accountKey]?.ToString() ?? "";
                        if (!string.IsNullOrWhiteSpace(acctVal) &&
                            acctVal.IndexOf("GRAND TOTAL", StringComparison.OrdinalIgnoreCase) < 0 &&
                            acctVal.IndexOf("TOTAL", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            accountSet.Add(acctVal);
                        }
                    }
                }
                summary.unique_accounts = accountSet.Count;
            }

            summary.transaction_count = dataSheet.non_empty_row_count;
        }

        private void ExtractNetArApSummary(ArReportSummaryOutput summary, List<ArReportSheetOutput> sheets)
        {
            var dataSheet = sheets.FirstOrDefault(s =>
                s.sheet_name.IndexOf("Net AR", StringComparison.OrdinalIgnoreCase) >= 0 &&
                !s.is_config_sheet);
            if (dataSheet == null) return;

            foreach (var row in dataSheet.preview_data)
            {
                foreach (var val in row.Values)
                {
                    var text = val?.ToString() ?? "";
                    if (string.IsNullOrEmpty(summary.local_currency) &&
                        (text.Equals("CNY", StringComparison.OrdinalIgnoreCase) ||
                         text.Equals("USD", StringComparison.OrdinalIgnoreCase) ||
                         text.Equals("EUR", StringComparison.OrdinalIgnoreCase)))
                    {
                        summary.local_currency = text;
                    }
                }
            }

            // 通过 column_headers 找到列号，再用 col_{N} 作为 key
            var ledgerColEntry = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Lgr", StringComparison.OrdinalIgnoreCase) >= 0 ||
                     h.Value.IndexOf("Ledger", StringComparison.OrdinalIgnoreCase) >= 0);

            var accountColEntry = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Account", StringComparison.OrdinalIgnoreCase) >= 0);

            var accountSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var ledgerKey = ledgerColEntry.Key > 0 ? $"col_{ledgerColEntry.Key}" : null;
            var accountKey = accountColEntry.Key > 0 ? $"col_{accountColEntry.Key}" : null;

            foreach (var row in dataSheet.full_data)
            {
                if (ledgerKey != null && row.ContainsKey(ledgerKey))
                {
                    var ledgerVal = row[ledgerKey]?.ToString() ?? "";
                    if (ledgerVal.Equals("AR", StringComparison.OrdinalIgnoreCase))
                        summary.ar_count++;
                    else if (ledgerVal.Equals("AP", StringComparison.OrdinalIgnoreCase))
                        summary.ap_count++;
                }

                if (accountKey != null && row.ContainsKey(accountKey))
                {
                    var acctVal = row[accountKey]?.ToString() ?? "";
                    if (!string.IsNullOrWhiteSpace(acctVal) &&
                        acctVal.IndexOf("GRAND TOTAL", StringComparison.OrdinalIgnoreCase) < 0 &&
                        acctVal.IndexOf("TOTAL", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        accountSet.Add(acctVal);
                    }
                }
            }


            summary.unique_accounts = accountSet.Count;
            summary.transaction_count = dataSheet.non_empty_row_count;
        }
    }
}