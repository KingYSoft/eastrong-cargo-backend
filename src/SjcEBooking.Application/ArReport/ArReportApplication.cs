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
                weekEndDate = weekStartDate.AddDays(7);
            }
            else
            {
                var now = DateTime.UtcNow;
                weekNum = ISOWeek.GetWeekOfYear(now);
                year = ISOWeek.GetYear(now);
                weekStartDate = ISOWeek.ToDateTime(year, weekNum, DayOfWeek.Monday);
                weekEndDate = weekStartDate.AddDays(7);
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

            // 并行处理文件识别（CPU密集型，互不依赖）
            var recognizeTasks = files.Select(f => Task.Run(() => RecognizeSingleFile(f))).ToArray();
            var recognizedResults = (await Task.WhenAll(recognizeTasks)).ToList();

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
        /// 解析 week 字符串，支持以下格式:
        /// 1. "Week 51 (Dec 14 – Dec 20)" — 完整格式，含日期范围
        /// 2. "1" / "51" — 纯数字周数，使用当前ISO年推断
        /// 3. "Week 1" / "Week 51" — 周数前缀格式，使用当前ISO年推断
        /// 返回: (year, weekNumber, weekStartDate, weekEndDate)
        /// </summary>
        private (int year, int weekNum, DateTime weekStart, DateTime weekEnd) ParseWeekString(string weekStr)
        {
            var now = DateTime.UtcNow;

            // 正则匹配: Week 51 (Dec 14 – Dec 20) 或 Week 51 (Dec 14 - Dec 20)
            var fullMatch = System.Text.RegularExpressions.Regex.Match(
                weekStr,
                @"Week\s+(\d+)\s*\(\s*(.+?)\s*[–\-]\s*(.+?)\s*\)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (fullMatch.Success)
            {
                int weekNum = int.Parse(fullMatch.Groups[1].Value);
                string startDateStr = fullMatch.Groups[2].Value.Trim();
                string endDateStr = fullMatch.Groups[3].Value.Trim();
                int currentYear = now.Year;

                // 尝试解析开始日期
                if (!DateTime.TryParseExact(
                    startDateStr + " " + currentYear,
                    "MMM d yyyy",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out DateTime weekStart))
                {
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

                // 跨年处理: 通过 weekEnd 月份 < weekStart 月份判断是否跨年
                if (weekEnd.Month < weekStart.Month)
                {
                    weekEnd = weekEnd.AddYears(1);
                }
                // 如果 weekStart 在未来（比当前日期晚超过30天），说明年份推断错误，应减一年
                if (weekStart > now.AddDays(30))
                {
                    weekStart = weekStart.AddYears(-1);
                    if (weekEnd.Year > weekStart.Year + 1)
                        weekEnd = weekEnd.AddYears(-1);
                }

                int year = ISOWeek.GetYear(weekStart);
                return (year, weekNum, weekStart, weekEnd);
            }

            // 尝试匹配 "Week 1" / "Week 51" 格式（无日期范围）
            var prefixMatch = System.Text.RegularExpressions.Regex.Match(
                weekStr,
                @"Week\s+(\d+)",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            if (prefixMatch.Success)
            {
                int weekNum = int.Parse(prefixMatch.Groups[1].Value);
                int year = ISOWeek.GetYear(now);
                var weekStart = ISOWeek.ToDateTime(year, weekNum, DayOfWeek.Monday);
                var weekEnd = weekStart.AddDays(6);
                return (year, weekNum, weekStart, weekEnd);
            }

            // 尝试解析纯数字周数（如 "1", "51"）
            if (int.TryParse(weekStr.Trim(), out int pureWeekNum) && pureWeekNum >= 1 && pureWeekNum <= 53)
            {
                int year = ISOWeek.GetYear(now);
                var weekStart = ISOWeek.ToDateTime(year, pureWeekNum, DayOfWeek.Monday);
                var weekEnd = weekStart.AddDays(6);
                return (year, pureWeekNum, weekStart, weekEnd);
            }

            throw new ArgumentException(
                $"Invalid week format: '{weekStr}'. Supported formats: 'Week 51 (Dec 14 – Dec 20)', 'Week 51', or '51'");
        }

        /// <summary>
        /// 根据 import_year/import_week 计算 ISO 周日期范围（半开区间 [weekStart, weekEnd)）
        /// </summary>
        private static (DateTime weekStart, DateTime weekEnd) GetWeekDateRange(int year, int weekNum)
        {
            var weekStart = ISOWeek.ToDateTime(year, weekNum, DayOfWeek.Monday);
            var weekEnd = weekStart.AddDays(7);
            return (weekStart, weekEnd);
        }

        /// <summary>
        /// 分页查询上传历史记录
        /// </summary>
        public async Task<ArImportLogQueryOutput> QueryImportLog(ArImportLogQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArImportLogRepository.GetAllReadonly();

            // 只查活跃记录
            query = query.Where(x => x.is_active == 1);

            if (input.import_year.HasValue && input.import_year.Value > 0)
                query = query.Where(x => x.import_year == input.import_year.Value);

            if (input.import_week.HasValue && input.import_week.Value > 0)
                query = query.Where(x => x.import_week == input.import_week.Value);

            if (!string.IsNullOrWhiteSpace(input.import_status))
                query = query.Where(x => x.import_status.ToLower() == input.import_status.ToLower());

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

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.org_header == orgHeaderPk);

            // 只查活跃记录
            query = query.Where(x => x.is_active == 1);

            if (!string.IsNullOrWhiteSpace(input.org_detail))
                query = query.Where(x => x.org_detail != null && x.org_detail.Contains(input.org_detail));

            if (!string.IsNullOrWhiteSpace(input.arp_std_terms))
                query = query.Where(x => x.arp_std_terms == input.arp_std_terms);

            if (!string.IsNullOrWhiteSpace(input.arp_credit_approved))
                query = query.Where(x => x.arp_credit_approved == input.arp_credit_approved);

            if (!string.IsNullOrWhiteSpace(input.arp_credit_on_hold))
                query = query.Where(x => x.arp_credit_on_hold == input.arp_credit_on_hold);

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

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

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.org_header == orgHeaderPk);

            if (!string.IsNullOrWhiteSpace(input.soa_account))
                query = query.Where(x => x.soa_account != null && x.soa_account.Contains(input.soa_account));

            if (!string.IsNullOrWhiteSpace(input.soa_currency))
                query = query.Where(x => x.soa_currency == input.soa_currency);

            if (!string.IsNullOrWhiteSpace(input.soa_status))
                query = query.Where(x => x.soa_status == input.soa_status);

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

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

            // 组织隔离（AR_AGING_SUMMARY 的 org_detail 存储的是 org_header_pk）
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.org_detail == orgHeaderPk);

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

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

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
                    aas_account_name = x.aas_account_name,
                    aas_invoice_no = x.aas_invoice_no,
                    aas_job_number = x.aas_job_number,
                    aas_house_ref = x.aas_house_ref,
                    aas_invoice_date = x.aas_invoice_date,
                    aas_due_date = x.aas_due_date,
                    aas_aging_days = x.aas_aging_days,
                    aas_aging_bucket = x.aas_aging_bucket,
                    aas_branch = x.aas_branch,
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

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.sys_company == orgHeaderPk);

            // search_keyword: 模糊匹配 Account、Job Number、Vessel
            if (!string.IsNullOrWhiteSpace(input.search_keyword))
            {
                var keyword = input.search_keyword.Trim();
                query = query.Where(x =>
                    (x.nam_ar_account != null && x.nam_ar_account.Contains(keyword)) ||
                    (x.nam_ap_account != null && x.nam_ap_account.Contains(keyword)) ||
                    (x.nam_job_number != null && x.nam_job_number.Contains(keyword)) ||
                    (x.nam_flight_vessel_voyage != null && x.nam_flight_vessel_voyage.Contains(keyword)));
            }

            // ar_ap_type: AR/AP类型筛选
            if (!string.IsNullOrWhiteSpace(input.ar_ap_type) &&
                !string.Equals(input.ar_ap_type, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(input.ar_ap_type, "AR", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(x => x.nam_ar_account != null);
                else if (string.Equals(input.ar_ap_type, "AP", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(x => x.nam_ap_account != null);
            }

            // transport_mode: 运输方式筛选
            if (!string.IsNullOrWhiteSpace(input.transport_mode) &&
                !string.Equals(input.transport_mode, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.nam_transport_mode == input.transport_mode);
            }

            // currency: 币种筛选
            if (!string.IsNullOrWhiteSpace(input.currency) &&
                !string.Equals(input.currency, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.nam_currency == input.currency);
            }

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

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
                    nam_etd = x.nam_etd,
                    nam_invoice_date = x.nam_invoice_date,
                    nam_type = x.nam_type,
                    nam_transaction_no = x.nam_transaction_no,
                    nam_match_status = x.nam_match_status,
                    nam_match_date = x.nam_match_date,
                    sys_company = x.sys_company,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            return new NetArApMatchingQueryOutput(count, rows);
        }

        // ========== 导出方法 ==========

        /// <summary>
        /// 导出上传历史记录为Excel
        /// </summary>
        public async Task<byte[]> ExportImportLog(ArImportLogQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArImportLogRepository.GetAllReadonly();

            // 只查活跃记录
            query = query.Where(x => x.is_active == 1);

            if (input.import_year.HasValue && input.import_year.Value > 0)
                query = query.Where(x => x.import_year == input.import_year.Value);

            if (input.import_week.HasValue && input.import_week.Value > 0)
                query = query.Where(x => x.import_week == input.import_week.Value);

            if (!string.IsNullOrWhiteSpace(input.import_status))
                query = query.Where(x => x.import_status.ToLower() == input.import_status.ToLower());

            if (!string.IsNullOrWhiteSpace(input.import_batch_no))
                query = query.Where(x => x.import_batch_no != null && x.import_batch_no.Contains(input.import_batch_no));

            var rows = await query
                .OrderByDescending(x => x.upload_date)
                .ThenByDescending(x => x.Id)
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

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Import Log");
            var headers = new[]
            {
                "Batch No", "Year", "Week", "Upload Date",
                "Main Details Rows", "Statement Rows", "Outstanding AR Rows", "Net AR&AP Rows", "Detail Rows",
                "Operator", "Status", "Error Message", "Active", "Create User", "Creation Time"
            };

            WriteHeaders(worksheet, headers);

            for (var i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var row = i + 2;
                worksheet.Cells[row, 1].Value = r.import_batch_no;
                worksheet.Cells[row, 2].Value = r.import_year;
                worksheet.Cells[row, 3].Value = r.import_week;
                worksheet.Cells[row, 4].Value = r.upload_date;
                worksheet.Cells[row, 5].Value = r.main_details_rows;
                worksheet.Cells[row, 6].Value = r.statement_rows;
                worksheet.Cells[row, 7].Value = r.outstanding_ar_rows;
                worksheet.Cells[row, 8].Value = r.net_ar_ap_rows;
                worksheet.Cells[row, 9].Value = r.detail_rows;
                worksheet.Cells[row, 10].Value = r.operator_name;
                worksheet.Cells[row, 11].Value = r.import_status;
                worksheet.Cells[row, 12].Value = r.error_message;
                worksheet.Cells[row, 13].Value = r.is_active;
                worksheet.Cells[row, 14].Value = r.create_user;
                worksheet.Cells[row, 15].Value = r.CreationTime;
            }

            if (rows.Count > 0)
            {
                var lastRow = rows.Count + 1;
                worksheet.Cells[2, 4, lastRow, 4].Style.Numberformat.Format = "yyyy-mm-dd";
                worksheet.Cells[2, 15, lastRow, 15].Style.Numberformat.Format = "yyyy-mm-dd";
            }

            worksheet.Cells[1, 1, Math.Max(rows.Count + 1, 1), headers.Length].AutoFilter = true;
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        /// <summary>
        /// 导出 AR_PROFILE 数据为Excel
        /// </summary>
        public async Task<byte[]> ExportArProfile(ArProfileQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArProfileRepository.GetAllReadonly();

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.org_header == orgHeaderPk);

            // 只查活跃记录
            query = query.Where(x => x.is_active == 1);

            if (!string.IsNullOrWhiteSpace(input.org_detail))
                query = query.Where(x => x.org_detail != null && x.org_detail.Contains(input.org_detail));

            if (!string.IsNullOrWhiteSpace(input.arp_std_terms))
                query = query.Where(x => x.arp_std_terms == input.arp_std_terms);

            if (!string.IsNullOrWhiteSpace(input.arp_credit_approved))
                query = query.Where(x => x.arp_credit_approved == input.arp_credit_approved);

            if (!string.IsNullOrWhiteSpace(input.arp_credit_on_hold))
                query = query.Where(x => x.arp_credit_on_hold == input.arp_credit_on_hold);

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

            var rows = await query
                .OrderByDescending(x => x.Id)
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

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AR Profile");
            var headers = new[]
            {
                "Org Detail", "UN/Loco", "Account Group", "Account Relationship",
                "Category", "Pay To Override", "Multi Currency Pay", "Tax",
                "Adjusted Credit Limit", "Use Settlement Group Limit",
                "Credit Approved", "Credit On Hold", "Review Due",
                "AR Settlement Group", "AR Debtor Group",
                "Std Terms", "DSB Terms", "DSB As Std Under",
                "Statement Pack", "WHS Inwards", "WHS Out", "WHS Calc Method",
                "Agreed Payment Method", "Active", "Create User", "Creation Time"
            };

            WriteHeaders(worksheet, headers);

            for (var i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var row = i + 2;
                worksheet.Cells[row, 1].Value = r.org_detail;
                worksheet.Cells[row, 2].Value = r.arp_unloco;
                worksheet.Cells[row, 3].Value = r.arp_account_group;
                worksheet.Cells[row, 4].Value = r.arp_account_relationship;
                worksheet.Cells[row, 5].Value = r.arp_category;
                worksheet.Cells[row, 6].Value = r.arp_pay_to_override;
                worksheet.Cells[row, 7].Value = r.arp_multi_currency_pay;
                worksheet.Cells[row, 8].Value = r.arp_tax;
                worksheet.Cells[row, 9].Value = r.arp_adjusted_credit_limit;
                worksheet.Cells[row, 10].Value = r.arp_use_settlement_group_limit;
                worksheet.Cells[row, 11].Value = r.arp_credit_approved;
                worksheet.Cells[row, 12].Value = r.arp_credit_on_hold;
                worksheet.Cells[row, 13].Value = r.arp_review_due;
                worksheet.Cells[row, 14].Value = r.ar_settlement_group;
                worksheet.Cells[row, 15].Value = r.ar_debtor_group;
                worksheet.Cells[row, 16].Value = r.arp_std_terms;
                worksheet.Cells[row, 17].Value = r.arp_dsb_terms;
                worksheet.Cells[row, 18].Value = r.arp_dsb_as_std_under;
                worksheet.Cells[row, 19].Value = r.arp_statement_pack;
                worksheet.Cells[row, 20].Value = r.arp_whs_inwards;
                worksheet.Cells[row, 21].Value = r.arp_whs_out;
                worksheet.Cells[row, 22].Value = r.arp_whs_calc_method;
                worksheet.Cells[row, 23].Value = r.arp_agreed_payment_method;
                worksheet.Cells[row, 24].Value = r.is_active;
                worksheet.Cells[row, 25].Value = r.create_user;
                worksheet.Cells[row, 26].Value = r.CreationTime;
            }

            if (rows.Count > 0)
            {
                var lastRow = rows.Count + 1;
                worksheet.Cells[2, 26, lastRow, 26].Style.Numberformat.Format = "yyyy-mm-dd";
            }

            worksheet.Cells[1, 1, Math.Max(rows.Count + 1, 1), headers.Length].AutoFilter = true;
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        /// <summary>
        /// 导出 SOA_RECORD 数据为Excel
        /// </summary>
        public async Task<byte[]> ExportSoaRecord(SoaRecordQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.SoaRecordRepository.GetAllReadonly();

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.org_header == orgHeaderPk);

            if (!string.IsNullOrWhiteSpace(input.soa_account))
                query = query.Where(x => x.soa_account != null && x.soa_account.Contains(input.soa_account));

            if (!string.IsNullOrWhiteSpace(input.soa_currency))
                query = query.Where(x => x.soa_currency == input.soa_currency);

            if (!string.IsNullOrWhiteSpace(input.soa_status))
                query = query.Where(x => x.soa_status == input.soa_status);

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

            var rows = await query
                .OrderByDescending(x => x.Id)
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

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("SOA Record");
            var headers = new[]
            {
                "Account", "Currency", "Date", "Cutoff Date",
                "Std Terms", "DSB Terms",
                "Total Balance", "Overdue Amount", "Page Count",
                "Bank SWIFT", "Bank Account", "Bank Name", "Bank Pay Ref",
                "Mail Payment Address", "Status",
                "Org Detail", "Create User", "Creation Time"
            };

            WriteHeaders(worksheet, headers);

            for (var i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var row = i + 2;
                worksheet.Cells[row, 1].Value = r.soa_account;
                worksheet.Cells[row, 2].Value = r.soa_currency;
                worksheet.Cells[row, 3].Value = r.soa_date;
                worksheet.Cells[row, 4].Value = r.soa_cutoff_date;
                worksheet.Cells[row, 5].Value = r.soa_std_terms;
                worksheet.Cells[row, 6].Value = r.soa_dsb_terms;
                worksheet.Cells[row, 7].Value = r.soa_total_balance;
                worksheet.Cells[row, 8].Value = r.soa_overdue_amount;
                worksheet.Cells[row, 9].Value = r.soa_page_count;
                worksheet.Cells[row, 10].Value = r.soa_bank_swift;
                worksheet.Cells[row, 11].Value = r.soa_bank_account;
                worksheet.Cells[row, 12].Value = r.soa_bank_name;
                worksheet.Cells[row, 13].Value = r.soa_bank_pay_ref;
                worksheet.Cells[row, 14].Value = r.soa_mail_payment_address;
                worksheet.Cells[row, 15].Value = r.soa_status;
                worksheet.Cells[row, 16].Value = r.org_detail;
                worksheet.Cells[row, 17].Value = r.create_user;
                worksheet.Cells[row, 18].Value = r.CreationTime;
            }

            if (rows.Count > 0)
            {
                var lastRow = rows.Count + 1;
                worksheet.Cells[2, 7, lastRow, 8].Style.Numberformat.Format = "#,##0.00";
                worksheet.Cells[2, 18, lastRow, 18].Style.Numberformat.Format = "yyyy-mm-dd";
            }

            worksheet.Cells[1, 1, Math.Max(rows.Count + 1, 1), headers.Length].AutoFilter = true;
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        /// <summary>
        /// 导出 AR_AGING_SUMMARY 数据为Excel
        /// </summary>
        public async Task<byte[]> ExportArAgingSummary(ArAgingSummaryQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.ArAgingSummaryRepository.GetAllReadonly();

            // 组织隔离（AR_AGING_SUMMARY 的 org_detail 存储的是 org_header_pk）
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.org_detail == orgHeaderPk);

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

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }


            var rows = await query
                .OrderByDescending(x => x.Id)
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
                    aas_account_name = x.aas_account_name,
                    aas_invoice_no = x.aas_invoice_no,
                    aas_job_number = x.aas_job_number,
                    aas_house_ref = x.aas_house_ref,
                    aas_invoice_date = x.aas_invoice_date,
                    aas_due_date = x.aas_due_date,
                    aas_aging_days = x.aas_aging_days,
                    aas_aging_bucket = x.aas_aging_bucket,
                    aas_branch = x.aas_branch,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("AR Aging Summary");
            var headers = new[]
            {
                "Account Code", "Account Name", "Invoice No",
                "Job Number", "House Ref",
                "Invoice Date", "Due Date", "Aging Days", "Aging Bucket",
                "Branch",
                "Invoice Currency", "Local Currency",
                "Exchange Rate", "Aging Method", "Period",
                "Invoice Amount",
                "Current Inv", "1 Period Inv", "2 Period Inv", "3 Period Inv", "3+ Period Inv", "Not Due Inv",
                "Current Local", "1 Period Local", "2 Period Local", "3 Period Local", "3+ Period Local", "Not Due Local",
                "Local Equivalent", "Overdue Inv", "Overdue Local",
                "Org Detail", "Create User", "Creation Time"
            };

            WriteHeaders(worksheet, headers);

            for (var i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var row = i + 2;
                worksheet.Cells[row, 1].Value = r.aas_account_code;
                worksheet.Cells[row, 2].Value = r.aas_account_name;
                worksheet.Cells[row, 3].Value = r.aas_invoice_no;
                worksheet.Cells[row, 4].Value = r.aas_job_number;
                worksheet.Cells[row, 5].Value = r.aas_house_ref;
                worksheet.Cells[row, 6].Value = r.aas_invoice_date;
                worksheet.Cells[row, 7].Value = r.aas_due_date;
                worksheet.Cells[row, 8].Value = r.aas_aging_days;
                worksheet.Cells[row, 9].Value = r.aas_aging_bucket;
                worksheet.Cells[row, 10].Value = r.aas_branch;
                worksheet.Cells[row, 11].Value = r.aas_invoice_currency;
                worksheet.Cells[row, 12].Value = r.aas_local_currency;
                worksheet.Cells[row, 13].Value = r.aas_exchange_rate;
                worksheet.Cells[row, 14].Value = r.aas_aging_method;
                worksheet.Cells[row, 15].Value = r.aas_period;
                worksheet.Cells[row, 16].Value = r.aas_invoice_amount;
                worksheet.Cells[row, 17].Value = r.aas_current_inv;
                worksheet.Cells[row, 18].Value = r.aas_1_period_inv;
                worksheet.Cells[row, 19].Value = r.aas_2_period_inv;
                worksheet.Cells[row, 20].Value = r.aas_3_period_inv;
                worksheet.Cells[row, 21].Value = r.aas_3plus_period_inv;
                worksheet.Cells[row, 22].Value = r.aas_not_due_inv;
                worksheet.Cells[row, 23].Value = r.aas_current_local;
                worksheet.Cells[row, 24].Value = r.aas_1_period_local;
                worksheet.Cells[row, 25].Value = r.aas_2_period_local;
                worksheet.Cells[row, 26].Value = r.aas_3_period_local;
                worksheet.Cells[row, 27].Value = r.aas_3plus_period_local;
                worksheet.Cells[row, 28].Value = r.aas_not_due_local;
                worksheet.Cells[row, 29].Value = r.aas_local_equivalent;
                worksheet.Cells[row, 30].Value = r.aas_overdue_inv;
                worksheet.Cells[row, 31].Value = r.aas_overdue_local;
                worksheet.Cells[row, 32].Value = r.org_detail;
                worksheet.Cells[row, 33].Value = r.create_user;
                worksheet.Cells[row, 34].Value = r.CreationTime;
            }

            if (rows.Count > 0)
            {
                var lastRow = rows.Count + 1;
                for (var col = 16; col <= 31; col++)
                {
                    worksheet.Cells[2, col, lastRow, col].Style.Numberformat.Format = "#,##0.00";
                }
                worksheet.Cells[2, 6, lastRow, 6].Style.Numberformat.Format = "yyyy-mm-dd";
                worksheet.Cells[2, 7, lastRow, 7].Style.Numberformat.Format = "yyyy-mm-dd";
                worksheet.Cells[2, 34, lastRow, 34].Style.Numberformat.Format = "yyyy-mm-dd";
            }

            worksheet.Cells[1, 1, Math.Max(rows.Count + 1, 1), headers.Length].AutoFilter = true;
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        /// <summary>
        /// 导出 NET_AR_AP_MATCHING 数据为Excel
        /// </summary>
        public async Task<byte[]> ExportNetArApMatching(NetArApMatchingQueryInput input)
        {
            input ??= new();

            var query = _repositoryService.NetArApMatchingRepository.GetAllReadonly();

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.sys_company == orgHeaderPk);

            // search_keyword: 模糊匹配 Account、Job Number、Vessel
            if (!string.IsNullOrWhiteSpace(input.search_keyword))
            {
                var keyword = input.search_keyword.Trim();
                query = query.Where(x =>
                    (x.nam_ar_account != null && x.nam_ar_account.Contains(keyword)) ||
                    (x.nam_ap_account != null && x.nam_ap_account.Contains(keyword)) ||
                    (x.nam_job_number != null && x.nam_job_number.Contains(keyword)) ||
                    (x.nam_flight_vessel_voyage != null && x.nam_flight_vessel_voyage.Contains(keyword)));
            }

            // ar_ap_type: AR/AP类型筛选
            if (!string.IsNullOrWhiteSpace(input.ar_ap_type) &&
                !string.Equals(input.ar_ap_type, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(input.ar_ap_type, "AR", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(x => x.nam_ar_account != null);
                else if (string.Equals(input.ar_ap_type, "AP", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(x => x.nam_ap_account != null);
            }

            // transport_mode: 运输方式筛选
            if (!string.IsNullOrWhiteSpace(input.transport_mode) &&
                !string.Equals(input.transport_mode, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.nam_transport_mode == input.transport_mode);
            }

            // currency: 币种筛选
            if (!string.IsNullOrWhiteSpace(input.currency) &&
                !string.Equals(input.currency, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.nam_currency == input.currency);
            }

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

            var rows = await query
                .OrderByDescending(x => x.Id)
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
                    nam_etd = x.nam_etd,
                    nam_invoice_date = x.nam_invoice_date,
                    nam_type = x.nam_type,
                    nam_transaction_no = x.nam_transaction_no,
                    nam_match_status = x.nam_match_status,
                    nam_match_date = x.nam_match_date,
                    sys_company = x.sys_company,
                    create_user = x.create_user,
                    CreationTime = x.CreationTime,
                })
                .ToListAsync();

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Net AR&AP Matching");
            var headers = new[]
            {
                "AR Account", "AP Account", "Currency",
                "AR Invoice Amount", "AP Invoice Amount", "Net Amount",
                "AR Exchange Rate", "AP Exchange Rate",
                "AR Local Amount", "AP Local Amount", "Net Local Amount",
                "Job Number", "House", "Master",
                "Transport Mode", "Flight/Vessel/Voyage",
                "Match Status", "Match Date",
                "Create User", "Creation Time"
            };

            WriteHeaders(worksheet, headers);

            for (var i = 0; i < rows.Count; i++)
            {
                var r = rows[i];
                var row = i + 2;
                worksheet.Cells[row, 1].Value = r.nam_ar_account;
                worksheet.Cells[row, 2].Value = r.nam_ap_account;
                worksheet.Cells[row, 3].Value = r.nam_currency;
                worksheet.Cells[row, 4].Value = r.nam_ar_invoice_amount;
                worksheet.Cells[row, 5].Value = r.nam_ap_invoice_amount;
                worksheet.Cells[row, 6].Value = r.nam_net_amount;
                worksheet.Cells[row, 7].Value = r.nam_ar_exchange_rate;
                worksheet.Cells[row, 8].Value = r.nam_ap_exchange_rate;
                worksheet.Cells[row, 9].Value = r.nam_ar_local_amount;
                worksheet.Cells[row, 10].Value = r.nam_ap_local_amount;
                worksheet.Cells[row, 11].Value = r.nam_net_local_amount;
                worksheet.Cells[row, 12].Value = r.nam_job_number;
                worksheet.Cells[row, 13].Value = r.nam_house;
                worksheet.Cells[row, 14].Value = r.nam_master;
                worksheet.Cells[row, 15].Value = r.nam_transport_mode;
                worksheet.Cells[row, 16].Value = r.nam_flight_vessel_voyage;
                worksheet.Cells[row, 17].Value = r.nam_match_status;
                worksheet.Cells[row, 18].Value = r.nam_match_date;
                worksheet.Cells[row, 19].Value = r.create_user;
                worksheet.Cells[row, 20].Value = r.CreationTime;
            }

            if (rows.Count > 0)
            {
                var lastRow = rows.Count + 1;
                for (var col = 4; col <= 11; col++)
                {
                    worksheet.Cells[2, col, lastRow, col].Style.Numberformat.Format = "#,##0.00";
                }
                worksheet.Cells[2, 20, lastRow, 20].Style.Numberformat.Format = "yyyy-mm-dd";
            }

            worksheet.Cells[1, 1, Math.Max(rows.Count + 1, 1), headers.Length].AutoFilter = true;
            worksheet.View.FreezePanes(2, 1);
            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            return package.GetAsByteArray();
        }

        /// <summary>
        /// 写入Excel表头（统一样式）
        /// </summary>
        private static void WriteHeaders(ExcelWorksheet worksheet, string[] headers)
        {
            for (var i = 0; i < headers.Length; i++)
            {
                worksheet.Cells[1, i + 1].Value = headers[i];
            }

            using var header = worksheet.Cells[1, 1, 1, headers.Length];
            header.Style.Font.Name = "Aptos";
            header.Style.Font.Size = 10;
            header.Style.Font.Bold = true;
            header.Style.Font.Color.SetColor(System.Drawing.Color.White);
            header.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            header.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 102, 0));
            header.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            header.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
            header.Style.WrapText = true;

            worksheet.Row(1).Height = 35;
        }


        /// <summary>
        /// 保存导入数据到数据库：先按报表类型写入对应目标表，最后写 AR_IMPORT_LOG 汇总记录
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

            // 0. 周期去重：如果当前周期已上传过，删除旧的 AR_IMPORT_LOG 记录
            var existingLogs = await _repositoryService.ArImportLogRepository
                .GetAllReadonly()
                .Where(x => x.import_year == output.import_year &&
                            x.import_week == output.import_week &&
                            x.is_active == 1 &&
                            x.org_header == orgHeaderPk)
                .ToListAsync();

            if (existingLogs.Count > 0)
            {
                // 提取旧批次号列表，用于精确清理目标表数据（不再依赖 CreationTime 时间范围）
                var oldBatchNos = existingLogs.Select(x => x.import_batch_no).Where(x => x != null).ToList();

                // 清理 AR_PROFILE（批量设为 inactive，按 import_batch_no 精确筛选）
                await _repositoryService.ArProfileRepository.GetAll()
                    .Where(x => x.org_header == orgHeaderPk &&
                                oldBatchNos.Contains(x.import_batch_no))
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.is_active, 0));

                // 清理 SOA_RECORD（批量设为 archived，按 import_batch_no 精确筛选）
                await _repositoryService.SoaRecordRepository.GetAll()
                    .Where(x => x.org_header == orgHeaderPk &&
                                oldBatchNos.Contains(x.import_batch_no))
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.soa_status, "archived"));

                // 清理 AR_AGING_SUMMARY（批量删除，按 import_batch_no 精确筛选）
                await _repositoryService.ArAgingSummaryRepository.GetAll()
                    .Where(x => x.org_detail == orgHeaderPk &&
                                oldBatchNos.Contains(x.import_batch_no))
                    .ExecuteDeleteAsync();

                // 清理 NET_AR_AP_MATCHING（批量删除，按 import_batch_no 精确筛选）
                await _repositoryService.NetArApMatchingRepository.GetAll()
                    .Where(x => x.sys_company == orgHeaderPk &&
                                oldBatchNos.Contains(x.import_batch_no))
                    .ExecuteDeleteAsync();

                // 标记旧 LOG 为 inactive（按组织筛选，避免误标记其他组织的记录）
                await _repositoryService.ArImportLogRepository.GetAll()
                    .Where(x => x.import_year == output.import_year &&
                                x.import_week == output.import_week &&
                                x.is_active == 1 &&
                                x.org_header == orgHeaderPk)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.is_active, 0));
            }


            // 1. 按报表类型保存数据到对应目标表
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

            // 2. 保存 AR_IMPORT_LOG（汇总记录，最后写入）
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
                org_header = orgHeaderPk,
                create_user = operatorName,
            };
            await _repositoryService.ArImportLogRepository.InsertAsync(importLog);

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

            // 构建列名查找字典，一次性完成所有列定位
            var colMap = BuildColumnIndex(dataSheet);
            var orgCol = LookupColumn(colMap, dataSheet, "Organization");
            var unlocoCol = LookupColumn(colMap, dataSheet, "UNLOCO");
            var acctGrpCol = LookupColumn(colMap, dataSheet, "Acct. Grp.");
            var acctRelCol = LookupColumn(colMap, dataSheet, "Acct. Rel.");
            var catCol = LookupColumn(colMap, dataSheet, "Cat.");
            var payToOverrideCol = LookupColumn(colMap, dataSheet, "Pay To Override");
            var taxCol = LookupColumn(colMap, dataSheet, "Tax");
            var multiCurPayCol = LookupColumn(colMap, dataSheet, "Multi Cur. Pay");
            var adjustedCreditLimitCol = LookupColumn(colMap, dataSheet, "Adjusted Credit Limit");
            var settlementGrpLimitCol = LookupColumn(colMap, dataSheet, "Settlement Grp. Limit");
            var creditApproveCol = LookupColumn(colMap, dataSheet, "Credit Approve");
            var creditOnHoldCol = LookupColumn(colMap, dataSheet, "Credit on Hold");
            var reviewDueCol = LookupColumn(colMap, dataSheet, "Review Due");
            var settlementGroupCol = LookupColumn(colMap, dataSheet, "Settlement Group");
            var stdTermsCol = LookupColumn(colMap, dataSheet, "Std. Terms");
            var dsbAsStdUnderCol = LookupColumn(colMap, dataSheet, "DSB as STD Under");
            var dsbTermCol = LookupColumn(colMap, dataSheet, "DSB Term");
            var statementPackCol = LookupColumn(colMap, dataSheet, "Statement Pack");
            var whsInwardsCol = LookupColumn(colMap, dataSheet, "WHS Inwards");
            var whsOutCol = LookupColumn(colMap, dataSheet, "WHS Out");
            var whsCalcMethodCol = LookupColumn(colMap, dataSheet, "WHS Calc. Method");
            var agreedPaymentMethodCol = LookupColumn(colMap, dataSheet, "Agreed Payment Method");

            var entities = new List<AR_PROFILE>();
            foreach (var row in dataSheet.full_data)
            {
                // 跳过 AUTOHEIGHTMODE 等非数据行
                if (IsNonDataRow(row))
                    continue;

                entities.Add(new AR_PROFILE
                {
                    pk = Guid.NewGuid().ToString(),
                    org_header = orgHeaderPk,
                    import_batch_no = output.import_batch_no,
                    org_detail = GetColValue(row, orgCol),
                    arp_unloco = GetColValue(row, unlocoCol),
                    arp_account_group = GetColValue(row, acctGrpCol),
                    arp_account_relationship = GetColValue(row, acctRelCol),
                    arp_category = GetColValue(row, catCol),
                    arp_pay_to_override = GetColValue(row, payToOverrideCol),
                    arp_tax = GetColValue(row, taxCol),
                    arp_multi_currency_pay = GetColValue(row, multiCurPayCol),
                    arp_adjusted_credit_limit = ParseDecimal(GetColValue(row, adjustedCreditLimitCol)),
                    arp_use_settlement_group_limit = GetColValue(row, settlementGrpLimitCol),
                    arp_credit_approved = GetColValue(row, creditApproveCol),
                    arp_credit_on_hold = GetColValue(row, creditOnHoldCol),
                    arp_review_due = GetColValue(row, reviewDueCol),
                    ar_settlement_group = GetColValue(row, settlementGroupCol),
                    arp_std_terms = GetColValue(row, stdTermsCol) ?? summary?.std_terms,
                    arp_dsb_as_std_under = GetColValue(row, dsbAsStdUnderCol),
                    arp_dsb_terms = GetColValue(row, dsbTermCol) ?? summary?.dsb_terms,
                    arp_statement_pack = GetColValue(row, statementPackCol),
                    arp_whs_inwards = GetColValue(row, whsInwardsCol),
                    arp_whs_out = GetColValue(row, whsOutCol),
                    arp_whs_calc_method = GetColValue(row, whsCalcMethodCol),
                    arp_agreed_payment_method = GetColValue(row, agreedPaymentMethodCol),
                    is_active = 1,
                    create_user = operatorName,
                });
            }

            if (entities.Count > 0)
            {
                foreach (var entity in entities)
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

            // 构建列名查找字典，一次性完成所有列定位
            var colMap = BuildColumnIndex(dataSheet);
            var dateCol = LookupColumn(colMap, dataSheet, "DATE");
            var dueDateCol = LookupColumn(colMap, dataSheet, "DUE DATE");
            var invAmtCol = LookupColumn(colMap, dataSheet, "INV. AMT");
            var balanceCol = LookupColumn(colMap, dataSheet, "BALANCE");
            var totalCol = LookupColumn(colMap, dataSheet, "TOTAL");

            // 从数据行提取 soa_date（第一条数据行的 DATE 列）
            string soaDate = null;
            string soaCutoffDate = null;
            decimal? soaOverdueAmount = null;
            decimal? soaTotalBalanceFromData = null;

            foreach (var row in dataSheet.full_data)
            {
                if (IsNonDataRow(row))
                    continue;

                if (string.IsNullOrEmpty(soaDate))
                    soaDate = GetColValue(row, dateCol);

                if (string.IsNullOrEmpty(soaCutoffDate))
                    soaCutoffDate = GetColValue(row, dueDateCol);

                // 累计 INV. AMT 作为 overdue_amount（只累加负值的绝对值，正值表示新增费用不算逾期）
                var invAmt = ParseDecimal(GetColValue(row, invAmtCol));
                if (invAmt.HasValue && invAmt.Value < 0)
                    soaOverdueAmount = (soaOverdueAmount ?? 0) + Math.Abs(invAmt.Value);

                // 取最后一行的 BALANCE 或 TOTAL 作为 total_balance
                var balanceVal = ParseDecimal(GetColValue(row, balanceCol));
                var totalVal = ParseDecimal(GetColValue(row, totalCol));
                if (totalVal.HasValue)
                    soaTotalBalanceFromData = totalVal;
                else if (balanceVal.HasValue)
                    soaTotalBalanceFromData = balanceVal;
            }

            var soaRecord = new SOA_RECORD
            {
                pk = Guid.NewGuid().ToString(),
                org_header = orgHeaderPk,
                import_batch_no = output.import_batch_no,
                org_detail = summary?.account_code,
                soa_account = summary?.account_code,
                soa_currency = summary?.currency,
                soa_date = soaDate,
                soa_cutoff_date = soaCutoffDate,
                soa_std_terms = summary?.std_terms,
                soa_dsb_terms = summary?.dsb_terms,
                soa_total_balance = ParseDecimal(summary?.total_balance) ?? soaTotalBalanceFromData,
                soa_overdue_amount = ParseDecimal(summary?.overdue_amount) ?? soaOverdueAmount,
                soa_page_count = summary?.page_count ?? 0,
                soa_bank_swift = summary?.bank_swift,
                soa_bank_account = summary?.bank_account,
                soa_bank_name = summary?.bank_name,
                soa_bank_pay_ref = summary?.pay_ref,
                soa_mail_payment_address = summary?.mail_payment_address,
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

            // 从 Filter 配置Sheet中提取 aging_method 和 period
            var filterSheet = result.sheets.FirstOrDefault(s =>
                s.sheet_name.Equals("Filter", StringComparison.OrdinalIgnoreCase));
            var agingMethod = ExtractFilterValue(filterSheet, "Aging");
            var period = ExtractFilterValue(filterSheet, "Period");

            // 构建列名查找字典，一次性完成所有列定位
            var colMap = BuildColumnIndex(dataSheet);
            var accountCol = LookupColumn(colMap, dataSheet, "Account");
            var dateCol = LookupColumn(colMap, dataSheet, "Date");
            var currencyCol = LookupColumn(colMap, dataSheet, "Cur");
            var exchangeCol = LookupColumn(colMap, dataSheet, "Exchange");
            var invoicedCol = LookupColumn(colMap, dataSheet, "Invoiced");
            var currentCol = LookupColumn(colMap, dataSheet, "Current");
            var period1Col = LookupColumn(colMap, dataSheet, "1 Period");
            var period2Col = LookupColumn(colMap, dataSheet, "2 Period");
            var period3Col = LookupColumn(colMap, dataSheet, "3 Period");
            var period3plusCol = LookupColumn(colMap, dataSheet, "3+ Period");
            var equivalentCol = LookupColumn(colMap, dataSheet, "Equivalent");
            var branchCol = LookupColumn(colMap, dataSheet, "Brn.");
            var userIdCol = LookupColumn(colMap, dataSheet, "User ID");
            var transactionNoCol = LookupColumn(colMap, dataSheet, "Transaction Number");
            var jobInvoiceNoCol = LookupColumn(colMap, dataSheet, "Job Invoice Number");
            var dueDateCol = LookupColumn(colMap, dataSheet, "Due Date");

            var now = DateTime.UtcNow;

            var entities = new List<AR_AGING_SUMMARY>();
            foreach (var row in dataSheet.full_data)
            {
                // 过滤汇总行和配置行
                if (IsTotalRow(row))
                    continue;
                if (IsNonDataRow(row))
                    continue;

                var accountValue = GetColValue(row, accountCol);
                if (string.IsNullOrWhiteSpace(accountValue))
                    continue;

                var exchangeRate = ParseDecimal(GetColValue(row, exchangeCol));
                var invoiceAmount = ParseDecimal(GetColValue(row, invoicedCol));
                var currentInv = ParseDecimal(GetColValue(row, currentCol));
                var period1Inv = ParseDecimal(GetColValue(row, period1Col));
                var period2Inv = ParseDecimal(GetColValue(row, period2Col));
                var period3Inv = ParseDecimal(GetColValue(row, period3Col));
                var period3plusInv = ParseDecimal(GetColValue(row, period3plusCol));
                var localEquivalent = ParseDecimal(GetColValue(row, equivalentCol));

                // 计算逾期金额 (1 Period + 2 Period + 3 Period + 3+ Period)
                var overdueInv = (period1Inv ?? 0) + (period2Inv ?? 0) + (period3Inv ?? 0) + (period3plusInv ?? 0);
                var notDueInv = currentInv;

                // Local 版本 = Invoice 版本 × Exchange Rate
                decimal? currentLocal = null;
                decimal? period1Local = null;
                decimal? period2Local = null;
                decimal? period3Local = null;
                decimal? period3plusLocal = null;
                decimal? overdueLocal = null;
                decimal? notDueLocal = null;

                if (exchangeRate.HasValue)
                {
                    currentLocal = currentInv * exchangeRate;
                    period1Local = period1Inv * exchangeRate;
                    period2Local = period2Inv * exchangeRate;
                    period3Local = period3Inv * exchangeRate;
                    period3plusLocal = period3plusInv * exchangeRate;
                    overdueLocal = overdueInv * exchangeRate;
                    notDueLocal = notDueInv * exchangeRate;
                }

                entities.Add(new AR_AGING_SUMMARY
                {
                    pk = Guid.NewGuid().ToString(),
                    tth_pk = orgHeaderPk,
                    org_detail = orgHeaderPk,
                    import_batch_no = output.import_batch_no,
                    aas_account_code = accountValue,
                    aas_invoice_currency = GetColValue(row, currencyCol),
                    aas_local_currency = summary?.local_currency,
                    aas_exchange_rate = exchangeRate,
                    aas_aging_method = agingMethod,
                    aas_period = period,
                    aas_invoice_amount = invoiceAmount,
                    aas_current_inv = currentInv,
                    aas_1_period_inv = period1Inv,
                    aas_2_period_inv = period2Inv,
                    aas_3_period_inv = period3Inv,
                    aas_3plus_period_inv = period3plusInv,
                    aas_not_due_inv = notDueInv,
                    aas_overdue_inv = overdueInv,
                    aas_local_equivalent = localEquivalent,
                    aas_current_local = currentLocal,
                    aas_1_period_local = period1Local,
                    aas_2_period_local = period2Local,
                    aas_3_period_local = period3Local,
                    aas_3plus_period_local = period3plusLocal,
                    aas_not_due_local = notDueLocal,
                    aas_overdue_local = overdueLocal,
                    aas_account_name = GetColValue(row, userIdCol),
                    aas_invoice_no = GetColValue(row, transactionNoCol),
                    aas_job_number = SplitJobHouse(GetColValue(row, jobInvoiceNoCol), out var houseRef),
                    aas_house_ref = houseRef,
                    aas_invoice_date = ParseDateTime(GetColValue(row, dateCol)),
                    aas_due_date = ParseDateTime(GetColValue(row, dueDateCol)),
                    aas_branch = GetColValue(row, branchCol),
                    create_user = operatorName,
                });

                // 计算账龄天数和区间
                var lastEntity = entities[entities.Count - 1];
                if (lastEntity.aas_invoice_date.HasValue)
                {
                    lastEntity.aas_aging_days = (int)(now - lastEntity.aas_invoice_date.Value).TotalDays;
                    lastEntity.aas_aging_bucket = ComputeAgingBucket(lastEntity.aas_aging_days.Value);
                }
            }

            if (entities.Count > 0)
            {
                foreach (var entity in entities)
                    await _repositoryService.ArAgingSummaryRepository.InsertAsync(entity);
            }
        }

        /// <summary>
        /// 保存 Net AR&amp;AP 数据到 NET_AR_AP_MATCHING 表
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

            // 构建列名查找字典，一次性完成所有列定位
            var colMap = BuildColumnIndex(dataSheet);
            var ledgerCol = LookupColumn(colMap, dataSheet, "Lgr");
            var accountCol = LookupColumn(colMap, dataSheet, "Account");
            var currencyCol = LookupColumn(colMap, dataSheet, "Cur");
            var invoiceTotalCol = LookupColumn(colMap, dataSheet, "Invoice Total");
            var exchangeCol = LookupColumn(colMap, dataSheet, "Exchange");
            var localTotalCol = LookupColumn(colMap, dataSheet, "Local Total");
            var jobCol = LookupColumn(colMap, dataSheet, "Job Number");
            var houseCol = LookupColumn(colMap, dataSheet, "House");
            var masterCol = LookupColumn(colMap, dataSheet, "Master");
            var transportModeCol = LookupColumn(colMap, dataSheet, "Transport Mode");
            var flightVesselCol = LookupColumn(colMap, dataSheet, "Flight/Vessel/Voyage");
            var etdCol = LookupColumn(colMap, dataSheet, "ETD");
            var invoiceDateCol = LookupColumn(colMap, dataSheet, "Invoice");
            var typeCol = LookupColumn(colMap, dataSheet, "Type");
            var transactionCol = LookupColumn(colMap, dataSheet, "Transaction");

            var entities = new List<NET_AR_AP_MATCHING>();
            foreach (var row in dataSheet.full_data)
            {
                if (IsTotalRow(row))
                    continue;
                if (IsNonDataRow(row))
                    continue;

                var ledgerValue = GetColValue(row, ledgerCol);
                var accountValue = GetColValue(row, accountCol);

                // 跳过无 Ledger 值的标题行（如 "ACCOUNT - 10000FOS 10000"）
                if (string.IsNullOrWhiteSpace(ledgerValue) &&
                    string.IsNullOrWhiteSpace(accountValue))
                    continue;

                var invoiceAmount = ParseDecimal(GetColValue(row, invoiceTotalCol));
                var exchangeRate = ParseDecimal(GetColValue(row, exchangeCol));
                var localTotal = ParseDecimal(GetColValue(row, localTotalCol));

                var isAR = ledgerValue != null && ledgerValue.Equals("AR", StringComparison.OrdinalIgnoreCase);
                var isAP = ledgerValue != null && ledgerValue.Equals("AP", StringComparison.OrdinalIgnoreCase);

                entities.Add(new NET_AR_AP_MATCHING
                {
                    pk = Guid.NewGuid().ToString(),
                    import_batch_no = output.import_batch_no,
                    nam_ar_account = isAR ? accountValue : null,
                    nam_ap_account = isAP ? accountValue : null,
                    nam_currency = GetColValue(row, currencyCol) ?? summary?.local_currency,
                    nam_ar_invoice_amount = isAR ? invoiceAmount : null,
                    nam_ap_invoice_amount = isAP ? invoiceAmount : null,
                    nam_net_amount = invoiceAmount,
                    nam_ar_exchange_rate = isAR ? exchangeRate : null,
                    nam_ap_exchange_rate = isAP ? exchangeRate : null,
                    nam_ar_local_amount = isAR ? localTotal : null,
                    nam_ap_local_amount = isAP ? localTotal : null,
                    nam_net_local_amount = localTotal,
                    nam_job_number = GetColValue(row, jobCol),
                    nam_house = GetColValue(row, houseCol),
                    nam_master = GetColValue(row, masterCol),
                    nam_transport_mode = GetColValue(row, transportModeCol),
                    nam_flight_vessel_voyage = GetColValue(row, flightVesselCol),
                    nam_etd = ParseDateTime(GetColValue(row, etdCol)),
                    nam_invoice_date = ParseDateTime(GetColValue(row, invoiceDateCol)),
                    nam_type = GetColValue(row, typeCol),
                    nam_transaction_no = GetColValue(row, transactionCol),
                    nam_match_status = "imported",
                    nam_match_date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                    sys_company = orgHeaderPk,
                    create_user = operatorName,
                });
            }

            if (entities.Count > 0)
            {
                foreach (var entity in entities)
                    await _repositoryService.NetArApMatchingRepository.InsertAsync(entity);
            }
        }

        /// <summary>
        /// 已知币种代码列表，用于从数据中识别币种字段
        /// </summary>
        private static readonly HashSet<string> KnownCurrencyCodes =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "CNY", "USD", "EUR", "GBP", "HKD", "JPY", "SGD", "AUD", "CAD", "NZD"
            };

        /// <summary>
        /// 判断文本是否为已知币种代码
        /// </summary>
        private static bool IsKnownCurrencyCode(string text)
        {
            return !string.IsNullOrEmpty(text) && KnownCurrencyCodes.Contains(text);
        }

        /// <summary>
        /// 从 Sheet 的 preview_data 中提取币种代码
        /// </summary>
        private static string ExtractCurrencyFromPreview(ArReportSheetOutput dataSheet)
        {
            if (dataSheet?.preview_data == null)
                return null;

            foreach (var row in dataSheet.preview_data)
            {
                foreach (var val in row.Values)
                {
                    var text = val?.ToString() ?? "";
                    if (IsKnownCurrencyCode(text))
                        return text;
                }
            }
            return null;
        }

        /// <summary>
        /// 将 Job Invoice Number 拆分为 Job Number 和 House Ref。
        /// 格式如 "S00286597/C" → job="S00286597", house="C"；"S00286212" → job="S00286212", house=null
        /// </summary>
        private static string SplitJobHouse(string jobInvoiceNo, out string houseRef)
        {
            houseRef = null;
            if (string.IsNullOrWhiteSpace(jobInvoiceNo))
                return null;

            var slashIdx = jobInvoiceNo.IndexOf('/');
            if (slashIdx > 0 && slashIdx < jobInvoiceNo.Length - 1)
            {
                houseRef = jobInvoiceNo.Substring(slashIdx + 1).Trim();
                return jobInvoiceNo.Substring(0, slashIdx).Trim();
            }
            return jobInvoiceNo.Trim();
        }

        /// <summary>
        /// 根据账龄天数计算账龄区间分桶。
        /// 0-30 → current，31-60 → period1，61-90 → period2，90+ → period3
        /// </summary>
        private static string ComputeAgingBucket(int agingDays)
        {
            if (agingDays <= 30)
                return "current";
            if (agingDays <= 60)
                return "period1";
            if (agingDays <= 90)
                return "period2";
            return "period3";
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

        /// <summary>
        /// 解析字符串为 DateTime?，支持多种常见格式，失败返回 null
        /// </summary>
        private static DateTime? ParseDateTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;
            var cleaned = value.Trim();
            string[] formats =
            {
                "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd", "yyyy/MM/dd HH:mm:ss",
                "yyyy/MM/dd HH:mm", "yyyy/MM/dd",
                "MM/dd/yyyy HH:mm:ss", "MM/dd/yyyy HH:mm",
                "MM/dd/yyyy", "dd-MM-yyyy HH:mm:ss",
                "dd-MM-yyyy HH:mm", "dd-MM-yyyy"
            };
            foreach (var fmt in formats)
            {
                if (DateTime.TryParseExact(cleaned, fmt,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out var result))
                    return result;
            }
            if (DateTime.TryParse(cleaned, out var generalResult))
                return generalResult;
            return null;
        }

        /// <summary>
        /// 在 column_headers 中查找包含指定关键词的列，优先精确匹配
        /// </summary>
        private static KeyValuePair<int, string> FindCol(ArReportSheetOutput sheet, string keyword)
        {
            // 优先精确匹配
            var exact = sheet.column_headers.FirstOrDefault(
                h => h.Value.Equals(keyword, StringComparison.OrdinalIgnoreCase));
            if (exact.Key > 0)
                return exact;

            // 其次前缀匹配
            var prefix = sheet.column_headers.FirstOrDefault(
                h => h.Value.StartsWith(keyword, StringComparison.OrdinalIgnoreCase));
            if (prefix.Key > 0)
                return prefix;

            // 最后包含匹配
            return sheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        /// <summary>
        /// 构建列名→列号的查找字典（case-insensitive），用于快速按名称定位列号。
        /// 同名列只保留第一个出现的列号，与 FindCol 的 FirstOrDefault 语义一致。
        /// </summary>
        private static Dictionary<string, int> BuildColumnIndex(ArReportSheetOutput sheet)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var h in sheet.column_headers)
            {
                if (h.Key > 0 && !string.IsNullOrWhiteSpace(h.Value))
                {
                    var name = h.Value.Trim();
                    if (!map.ContainsKey(name))
                        map[name] = h.Key;
                }
            }
            return map;
        }

        /// <summary>
        /// 先查字典精确匹配，找不到再 fallback 到 FindCol 的前缀/包含匹配
        /// </summary>
        private static int LookupColumn(Dictionary<string, int> colMap, ArReportSheetOutput sheet, string keyword)
        {
            if (colMap.TryGetValue(keyword, out var idx))
                return idx;
            return FindCol(sheet, keyword).Key;
        }

        /// <summary>
        /// 从数据行中提取指定列号的值
        /// </summary>
        private static string GetColValue(Dictionary<string, object> row, int colIndex)
        {
            return colIndex > 0
                ? row.GetValueOrDefault($"col_{colIndex}")?.ToString()?.Trim()
                : null;
        }

        /// <summary>
        /// 在 column_headers 中查找第 n 个包含指定关键词的列（n 从 1 开始）
        /// </summary>
        private static KeyValuePair<int, string> FindNthCol(ArReportSheetOutput sheet, string keyword, int nth)
        {
            var matches = sheet.column_headers
                .Where(h => h.Value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
            if (matches.Count >= nth)
                return matches[nth - 1];
            return default;
        }

        /// <summary>
        /// 从数据行中提取指定列的值
        /// </summary>
        private static string GetColValue(Dictionary<string, object> row, KeyValuePair<int, string> col)
        {
            return col.Key > 0
                ? row.GetValueOrDefault($"col_{col.Key}")?.ToString()?.Trim()
                : null;
        }

        /// <summary>
        /// 判断是否为 TOTAL 汇总行（某个单元格值精确等于 GRAND TOTAL 或 TOTAL）
        /// </summary>
        private static bool IsTotalRow(Dictionary<string, object> row)
        {
            foreach (var val in row.Values)
            {
                var text = val?.ToString()?.Trim() ?? "";
                if (text.Equals("GRAND TOTAL", StringComparison.OrdinalIgnoreCase) ||
                    text.Equals("TOTAL", StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 判断是否为非数据行（AUTOHEIGHTMODE、配置行等）
        /// </summary>
        private static bool IsNonDataRow(Dictionary<string, object> row)
        {
            foreach (var val in row.Values)
            {
                var text = val?.ToString();
                if (text == null)
                    continue;
                if (text.IndexOf("AUTOHEIGHTMODE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("PageStyle", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    text.IndexOf("DataContext", StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 从 Filter 配置Sheet中提取指定字段值。
        /// Filter sheet 格式：字段名在 col_1，后续行中 col_2='Default' 对应 col_3 为默认值。
        /// 若找不到 Default 行，则 fallback 到同行下一个非空值。
        /// </summary>
        private static string ExtractFilterValue(ArReportSheetOutput filterSheet, string fieldName)
        {
            if (filterSheet == null || filterSheet.preview_data == null)
                return null;

            var rows = filterSheet.preview_data.ToList();
            for (int rowIdx = 0; rowIdx < rows.Count; rowIdx++)
            {
                var row = rows[rowIdx];
                // 在 col_1 中查找字段名
                if (row.TryGetValue("col_1", out var col1Val) &&
                    col1Val?.ToString()?.IndexOf(fieldName, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // 从当前行开始向下查找 Default 行
                    for (int scanIdx = rowIdx; scanIdx < rows.Count; scanIdx++)
                    {
                        var scanRow = rows[scanIdx];
                        // 遇到下一个字段定义（col_1 有值且不是当前字段）则停止
                        if (scanIdx > rowIdx &&
                            scanRow.TryGetValue("col_1", out var nextCol1) &&
                            !string.IsNullOrWhiteSpace(nextCol1?.ToString()) &&
                            !nextCol1.ToString().Equals(fieldName, StringComparison.OrdinalIgnoreCase))
                            break;

                        if (scanRow.TryGetValue("col_2", out var col2Val) &&
                            string.Equals(col2Val?.ToString(), "Default", StringComparison.OrdinalIgnoreCase))
                        {
                            if (scanRow.TryGetValue("col_3", out var col3Val) &&
                                !string.IsNullOrWhiteSpace(col3Val?.ToString()))
                                return col3Val.ToString().Trim();
                        }
                    }

                    // Fallback：取同行中下一个非空非字段名的值
                    var values = row.Values.ToList();
                    foreach (var val in values)
                    {
                        var text = val?.ToString() ?? "";
                        if (!string.IsNullOrWhiteSpace(text) &&
                            !text.Equals(fieldName, StringComparison.OrdinalIgnoreCase) &&
                            !text.Equals("Type", StringComparison.OrdinalIgnoreCase) &&
                            !text.Equals("Type ", StringComparison.OrdinalIgnoreCase))
                            return text.Trim();
                    }
                }
            }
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

            var maxCols = worksheet.Dimension?.End.Column ?? 0;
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
        /// 在前50行中找到包含最多已知列名关键词的行作为表头行
        /// </summary>
        private int FindHeaderRow(ExcelWorksheet worksheet, int maxCols, int totalRows)
        {
            int bestRow = 1;
            int bestScore = 0;

            int searchRows = Math.Min(50, totalRows);
            for (int row = 1; row <= searchRows; row++)
            {
                int score = 0;
                for (int col = 1; col <= maxCols; col++)
                {
                    var cellText = worksheet.Cells[row, col].Text;
                    if (string.IsNullOrWhiteSpace(cellText)) continue;

                    foreach (var keyword in KnownHeaderKeywords)
                    {
                        // 优先精确匹配，其次前缀匹配，最后包含匹配
                        if (cellText.Equals(keyword, StringComparison.OrdinalIgnoreCase))
                        {
                            score += 3;
                            break;
                        }
                        if (cellText.StartsWith(keyword, StringComparison.OrdinalIgnoreCase))
                        {
                            score += 2;
                            break;
                        }
                        if (cellText.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            score += 1;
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
                        text.Length >= 5 && text.Length <= 20 &&
                        text.All(c => char.IsUpper(c) || char.IsDigit(c)))
                    {
                        summary.account_code = text;
                    }
                }
            }

            if (dataSheet.column_headers.Count > 0 && dataSheet.full_data.Count > 0)
            {
                // 通过 column_headers 映射找到列号，再用 col_{N} 作为 key 查找
                var currencyCol = dataSheet.column_headers.FirstOrDefault(
                    h => h.Value.IndexOf("Cur", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         h.Value.IndexOf("Currency", StringComparison.OrdinalIgnoreCase) >= 0);
                if (currencyCol.Key > 0)
                {
                    var currencyKey = $"col_{currencyCol.Key}";
                    // 遍历所有数据行，直到找到非空值
                    foreach (var row in dataSheet.full_data)
                    {
                        if (row.ContainsKey(currencyKey))
                        {
                            var currencyVal = row[currencyKey]?.ToString();
                            if (!string.IsNullOrWhiteSpace(currencyVal))
                            {
                                summary.currency = currencyVal;
                                break;
                            }
                        }
                    }
                }

                var termsCol = dataSheet.column_headers.FirstOrDefault(
                    h => h.Value.IndexOf("Std. Terms", StringComparison.OrdinalIgnoreCase) >= 0 ||
                         h.Value.IndexOf("Terms", StringComparison.OrdinalIgnoreCase) >= 0);
                if (termsCol.Key > 0)
                {
                    var termsKey = $"col_{termsCol.Key}";
                    // 遍历所有数据行，直到找到非空值
                    foreach (var row in dataSheet.full_data)
                    {
                        if (row.ContainsKey(termsKey))
                        {
                            var termsVal = row[termsKey]?.ToString();
                            if (!string.IsNullOrWhiteSpace(termsVal))
                            {
                                summary.std_terms = termsVal;
                                break;
                            }
                        }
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
                        text.Length >= 5 && text.Length <= 20 &&
                        text.All(c => char.IsUpper(c) || char.IsDigit(c)))
                    {
                        summary.account_code = text;
                    }

                    // 提取币种代码（复用CNY-1KnownCurrencyCodes 列表，保持与全局一致）
                    if (string.IsNullOrEmpty(summary.currency) && IsKnownCurrencyCode(text))
                    {
                        summary.currency = text;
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

            // 通过 column_headers 定位 "Balance"/"Total" 列，再从数据行提取数值
            var balanceCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Balance", StringComparison.OrdinalIgnoreCase) >= 0);
            var totalCol = dataSheet.column_headers.FirstOrDefault(
                h => h.Value.IndexOf("Total", StringComparison.OrdinalIgnoreCase) >= 0);

            // 优先用 Balance 列，其次用 Total 列
            var targetCol = balanceCol.Key > 0 ? balanceCol : totalCol;
            if (targetCol.Key > 0)
            {
                var balanceKey = $"col_{targetCol.Key}";
                // 优先取最后一行的值（SOA 的 Balance 列通常是累计余额，最后一行即总余额）
                decimal? lastVal = null;
                for (int i = dataSheet.full_data.Count - 1; i >= 0; i--)
                {
                    var row = dataSheet.full_data[i];
                    if (row.ContainsKey(balanceKey))
                    {
                        var parsed = ParseDecimal(row[balanceKey]?.ToString());
                        if (parsed.HasValue)
                        {
                            lastVal = parsed;
                            break;
                        }
                    }
                }

                if (lastVal.HasValue && lastVal.Value > 0)
                {
                    summary.total_balance = lastVal.Value.ToString("N2");
                }
                else
                {
                    // 备选：取最大值
                    decimal maxVal = 0;
                    foreach (var row in dataSheet.full_data)
                    {
                        if (row.ContainsKey(balanceKey))
                        {
                            var parsed = ParseDecimal(row[balanceKey]?.ToString());
                            if (parsed.HasValue && parsed.Value > maxVal)
                            {
                                maxVal = parsed.Value;
                            }
                        }
                    }
                    if (maxVal > 0)
                    {
                        summary.total_balance = maxVal.ToString("N2");
                    }
                }
            }

            // 通过 column_headers 定位 "Cur"/"Currency" 列，提取币种
            if (string.IsNullOrEmpty(summary.currency))
            {
                var currencyCol = dataSheet.column_headers.FirstOrDefault(
                    h => h.Value.IndexOf("Cur", StringComparison.OrdinalIgnoreCase) >= 0);
                if (currencyCol.Key > 0)
                {
                    var currencyKey = $"col_{currencyCol.Key}";
                    foreach (var row in dataSheet.full_data)
                    {
                        if (row.ContainsKey(currencyKey))
                        {
                            var currencyVal = row[currencyKey]?.ToString();
                            if (!string.IsNullOrWhiteSpace(currencyVal))
                            {
                                summary.currency = currencyVal;
                                break;
                            }
                        }
                    }
                }
            }

            // 提取 STD TERMS / DSB TERMS / PAGE / Overdue 信息（页眉区域的标签+值格式）
            foreach (var row in dataSheet.full_data)
            {
                foreach (var kvp in row)
                {
                    var text = kvp.Value?.ToString() ?? "";
                    if (!kvp.Key.StartsWith("col_") || !int.TryParse(kvp.Key.Substring(4), out int labelColNum))
                        continue;

                    // STD TERMS：标签在某列，值在右侧列
                    if (string.IsNullOrEmpty(summary.std_terms) &&
                        text.IndexOf("STD TERMS", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        summary.std_terms = FindRightCellValue(row, labelColNum);
                    }

                    // DSB TERMS：同上
                    if (string.IsNullOrEmpty(summary.dsb_terms) &&
                        text.IndexOf("DSB TERMS", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        summary.dsb_terms = FindRightCellValue(row, labelColNum);
                    }

                    // PAGE："1 of 3" 格式，提取总页数
                    if (summary.page_count == 0 &&
                        text.IndexOf("PAGE", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var pageVal = FindRightCellValue(row, labelColNum);
                        if (!string.IsNullOrEmpty(pageVal))
                        {
                            var pageMatch = System.Text.RegularExpressions.Regex.Match(
                                pageVal, @"(\d+)\s*of\s*(\d+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                            if (pageMatch.Success)
                                summary.page_count = int.Parse(pageMatch.Groups[2].Value);
                        }
                    }

                    // Overdue at statement date：从文本中提取金额
                    if (string.IsNullOrEmpty(summary.overdue_amount) &&
                        text.IndexOf("Overdue at statement date", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        var overdueMatch = System.Text.RegularExpressions.Regex.Match(
                            text, @"Overdue at statement date:\s*([\d,]+\.?\d*)",
                            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                        if (overdueMatch.Success)
                            summary.overdue_amount = overdueMatch.Groups[1].Value;
                    }
                }
            }

            // 提取邮寄付款地址（Mail Payments To: 标签后续行的同列值）
            for (int i = 0; i < dataSheet.full_data.Count; i++)
            {
                var rowAllText = string.Join(" ", dataSheet.full_data[i].Values.Select(v => v?.ToString() ?? ""));
                if (rowAllText.IndexOf("Mail Payments To", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                foreach (var kvp in dataSheet.full_data[i])
                {
                    var text = kvp.Value?.ToString() ?? "";
                    if (text.IndexOf("Mail Payments To", StringComparison.OrdinalIgnoreCase) < 0)
                        continue;
                    if (!kvp.Key.StartsWith("col_") || !int.TryParse(kvp.Key.Substring(4), out int addrColNum))
                        continue;

                    var addrKey = $"col_{addrColNum}";
                    for (int j = i + 1; j < Math.Min(i + 10, dataSheet.full_data.Count); j++)
                    {
                        if (dataSheet.full_data[j].ContainsKey(addrKey))
                        {
                            var addrVal = dataSheet.full_data[j][addrKey]?.ToString();
                            if (!string.IsNullOrWhiteSpace(addrVal))
                            {
                                summary.mail_payment_address = addrVal;
                                break;
                            }
                        }
                    }
                    break;
                }
                if (!string.IsNullOrEmpty(summary.mail_payment_address))
                    break;
            }

            summary.transaction_count = dataSheet.non_empty_row_count;
        }

        /// <summary>
        /// 在同一行中，从指定列号右侧查找第一个非空单元格值
        /// </summary>
        private string FindRightCellValue(Dictionary<string, object> row, int fromColNum)
        {
            for (int c = fromColNum + 1; c <= fromColNum + 20; c++)
            {
                var key = $"col_{c}";
                if (row.ContainsKey(key))
                {
                    var val = row[key]?.ToString();
                    if (!string.IsNullOrWhiteSpace(val))
                        return val;
                }
            }
            return null;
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

            if (string.IsNullOrEmpty(summary.local_currency))
            {
                summary.local_currency = ExtractCurrencyFromPreview(dataSheet);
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

            if (string.IsNullOrEmpty(summary.local_currency))
            {
                summary.local_currency = ExtractCurrencyFromPreview(dataSheet);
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

        /// <summary>
        /// 首页统计面板：meta + summary + agentRanking + agingByCurrency
        /// 支持 period(YYYY-MM)、currencies(多选)、branch、aging_method、group_by 筛选参数
        /// </summary>
        public async Task<ArReportStatisticsOutput> GetStatistics(ArReportStatisticsInput input)
        {
            input ??= new ArReportStatisticsInput();

            var output = new ArReportStatisticsOutput();

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";

            // ===== 时间范围筛选 =====
            DateTime? filterStart = null;
            DateTime? filterEnd = null;
            int? currentYear = null;
            int? currentWeek = null;

            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                currentYear = input.import_year.Value;
                currentWeek = input.import_week.Value;
                filterStart = ISOWeek.ToDateTime(currentYear.Value, currentWeek.Value, DayOfWeek.Monday);
                filterEnd = filterStart.Value.AddDays(7);
            }
            else if (!string.IsNullOrWhiteSpace(input.period))
            {
                // period 格式 YYYY-MM（如 "2026-10"），解析为该月日期范围
                var parts = input.period.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0], out int year) && int.TryParse(parts[1], out int month))
                {
                    filterStart = new DateTime(year, month, 1);
                    filterEnd = filterStart.Value.AddMonths(1);
                }
            }

            // ===== 分支筛选：通过 ORG_DETAIL.controlling_branch 关联 =====
            // "ALL" 或空值不筛选，具体分支代码则关联查询
            List<string> branchOrgDetailPks = null;
            if (!string.IsNullOrWhiteSpace(input.branch) &&
                !string.Equals(input.branch, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                branchOrgDetailPks = await _repositoryService.OrgDetailRepository.GetAllReadonly()
                    .Where(x => x.controlling_branch == input.branch
                        && (string.IsNullOrEmpty(orgHeaderPk) || x.org_header == orgHeaderPk))
                    .Select(x => x.pk)
                    .ToListAsync();
            }

            // ===== 币种多选筛选 =====
            var currencyList = input.currencies ?? new List<string>();
            currencyList = currencyList.Where(c => !string.IsNullOrWhiteSpace(c)).Distinct().ToList();

            // ===== 查询 AR_AGING_SUMMARY 数据（核心数据源） =====
            var arAgingQuery = _repositoryService.ArAgingSummaryRepository.GetAllReadonly();
            if (!string.IsNullOrEmpty(orgHeaderPk))
                arAgingQuery = arAgingQuery.Where(x => x.org_detail == orgHeaderPk);
            if (filterStart.HasValue)
                arAgingQuery = arAgingQuery.Where(
                    x => x.CreationTime >= filterStart.Value && x.CreationTime < filterEnd.Value);
            if (branchOrgDetailPks != null)
                arAgingQuery = arAgingQuery.Where(x => branchOrgDetailPks.Contains(x.org_detail));
            if (currencyList.Count > 0)
                arAgingQuery = arAgingQuery.Where(x => currencyList.Contains(x.aas_invoice_currency));
            if (!string.IsNullOrWhiteSpace(input.aging_method))
                arAgingQuery = arAgingQuery.Where(x => x.aas_aging_method == input.aging_method);

            var arAgingRecords = await arAgingQuery.ToListAsync();

            // ===== 1. meta =====
            // period 格式：有 import_year/import_week 时用 YYYYWW，否则用当前 YYYYMM
            string periodStr;

            if (currentYear.HasValue && currentWeek.HasValue)
            {
                periodStr = $"{currentYear.Value}{currentWeek.Value:D2}";
            }
            else
            {
                var now = DateTime.UtcNow;
                periodStr = $"{now:yyyyMM}";
            }

            output.meta = new ArReportStatisticsMeta
            {
                period = periodStr,
                baseCurrency = "CNY",
                exchangeRateDate = periodStr,
            };

            // 环比变化：与上一期比较 totalDue
            decimal currentTotalDue = arAgingRecords.Sum(x =>
                (x.aas_not_due_inv ?? 0) + (x.aas_1_period_inv ?? 0) +
                (x.aas_2_period_inv ?? 0) + (x.aas_3_period_inv ?? 0) +
                (x.aas_3plus_period_inv ?? 0));

            if (currentYear.HasValue && currentWeek.HasValue)
            {
                // 查询上一期数据
                int prevYear = currentYear.Value;
                int prevWeek = currentWeek.Value - 1;
                if (prevWeek < 1)
                {
                    prevYear--;
                    prevWeek = 52; // 简化处理，ISO 周最大 52 或 53
                }

                var prevStart = ISOWeek.ToDateTime(prevYear, prevWeek, DayOfWeek.Monday);
                var prevEnd = prevStart.AddDays(7);

                var prevQuery = _repositoryService.ArAgingSummaryRepository.GetAllReadonly();
                if (!string.IsNullOrEmpty(orgHeaderPk))
                    prevQuery = prevQuery.Where(x => x.org_detail == orgHeaderPk);
                prevQuery = prevQuery.Where(
                    x => x.CreationTime >= prevStart && x.CreationTime < prevEnd);
                if (branchOrgDetailPks != null)
                    prevQuery = prevQuery.Where(x => branchOrgDetailPks.Contains(x.org_detail));
                if (currencyList.Count > 0)
                    prevQuery = prevQuery.Where(x => currencyList.Contains(x.aas_invoice_currency));
                if (!string.IsNullOrWhiteSpace(input.aging_method))
                    prevQuery = prevQuery.Where(x => x.aas_aging_method == input.aging_method);

                var prevRecords = await prevQuery.ToListAsync();
                decimal prevTotalDue = prevRecords.Sum(x =>
                    (x.aas_not_due_inv ?? 0) + (x.aas_1_period_inv ?? 0) +
                    (x.aas_2_period_inv ?? 0) + (x.aas_3_period_inv ?? 0) +
                    (x.aas_3plus_period_inv ?? 0));

                if (prevTotalDue > 0)
                {
                    output.meta.momChangePct = Math.Round(
                        (currentTotalDue - prevTotalDue) / prevTotalDue * 100, 1);
                    output.meta.momDirection = output.meta.momChangePct >= 0 ? "up" : "down";
                }
            }

            // ===== 2. summary =====
            // 账龄分桶映射：
            //   current  = aas_not_due_inv（未到期/0天）
            //   period1  = aas_1_period_inv（1-30天）
            //   period2  = aas_2_period_inv（31-60天）
            //   period3  = aas_3_period_inv + aas_3plus_period_inv（61+天）
            decimal currentAmt = arAgingRecords.Sum(x => x.aas_not_due_inv ?? 0);
            decimal period1Amt = arAgingRecords.Sum(x => x.aas_1_period_inv ?? 0);
            decimal period2Amt = arAgingRecords.Sum(x => x.aas_2_period_inv ?? 0);
            decimal period3Amt = arAgingRecords.Sum(x =>
                (x.aas_3_period_inv ?? 0) + (x.aas_3plus_period_inv ?? 0));
            decimal totalDue = currentAmt + period1Amt + period2Amt + period3Amt;

            // 本地等值（CNY）
            decimal currentLocal = arAgingRecords.Sum(x => x.aas_not_due_local ?? 0);
            decimal period1Local = arAgingRecords.Sum(x => x.aas_1_period_local ?? 0);
            decimal period2Local = arAgingRecords.Sum(x => x.aas_2_period_local ?? 0);
            decimal period3Local = arAgingRecords.Sum(x =>
                (x.aas_3_period_local ?? 0) + (x.aas_3plus_period_local ?? 0));
            decimal localCnyEquivalent = currentLocal + period1Local + period2Local + period3Local;

            output.summary = new ArReportStatisticsSummary
            {
                totalDue = totalDue,
                localCnyEquivalent = localCnyEquivalent,
                buckets = new List<ArReportSummaryBucket>
                {
                    new ArReportSummaryBucket
                    {
                        key = "current",
                        label = "Current (Not Due)",
                        days = "0",
                        amount = currentAmt,
                        ratioPct = totalDue > 0 ? Math.Round(currentAmt / totalDue * 100, 1) : 0,
                    },
                    new ArReportSummaryBucket
                    {
                        key = "period1",
                        label = "1 Period (1-30 Days)",
                        days = "1-30",
                        amount = period1Amt,
                        ratioPct = totalDue > 0 ? Math.Round(period1Amt / totalDue * 100, 1) : 0,
                    },
                    new ArReportSummaryBucket
                    {
                        key = "period2",
                        label = "2 Period (31-60 Days)",
                        days = "31-60",
                        amount = period2Amt,
                        ratioPct = totalDue > 0 ? Math.Round(period2Amt / totalDue * 100, 1) : 0,
                    },
                    new ArReportSummaryBucket
                    {
                        key = "period3",
                        label = "3+ Period (61+ Days)",
                        days = "61+",
                        amount = period3Amt,
                        ratioPct = totalDue > 0 ? Math.Round(period3Amt / totalDue * 100, 1) : 0,
                    },
                },
            };

            // ===== 3. agentRanking =====
            // 按账户代码分组，取 Top 12，计算覆盖率
            var agentGroups = arAgingRecords
                .Where(x => !string.IsNullOrWhiteSpace(x.aas_account_code))
                .GroupBy(x => x.aas_account_code)
                .Select(g => new
                {
                    code = g.Key,
                    current = g.Sum(x => x.aas_not_due_inv ?? 0),
                    period1 = g.Sum(x => x.aas_1_period_inv ?? 0),
                    period2 = g.Sum(x => x.aas_2_period_inv ?? 0),
                    period3 = g.Sum(x =>
                        (x.aas_3_period_inv ?? 0) + (x.aas_3plus_period_inv ?? 0)),
                })
                .Select(a => new
                {
                    a.code,
                    a.current,
                    a.period1,
                    a.period2,
                    a.period3,
                    total = a.current + a.period1 + a.period2 + a.period3,
                    overdueTotal = a.period1 + a.period2 + a.period3,
                })
                .OrderByDescending(a => a.total)
                .ToList();

            int topN = 12;
            var topAgents = agentGroups.Take(topN).ToList();

            // 覆盖率：Top N 的逾期金额占全部逾期金额的百分比
            decimal allOverdue = agentGroups.Sum(a => a.overdueTotal);
            decimal topOverdue = topAgents.Sum(a => a.overdueTotal);
            decimal coveragePct = allOverdue > 0
                ? Math.Round(topOverdue / allOverdue * 100, 1)
                : 0;

            // 查询账户名称（从 AR_PROFILE 关联）
            var accountCodes = topAgents.Select(a => a.code).Distinct().ToList();
            var accountNames = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (accountCodes.Count > 0)
            {
                var profileQuery = _repositoryService.ArProfileRepository.GetAllReadonly();
                if (!string.IsNullOrEmpty(orgHeaderPk))
                    profileQuery = profileQuery.Where(x => x.org_header == orgHeaderPk);
                var profiles = await profileQuery
                    .Where(x => accountCodes.Contains(x.org_detail))
                    .Select(x => new { x.org_detail, x.arp_account_group })
                    .ToListAsync();
                foreach (var p in profiles)
                {
                    accountNames[p.org_detail] = p.arp_account_group ?? p.org_detail;
                }
            }

            output.agentRanking = new ArReportAgentRanking
            {
                topN = topN,
                coveragePctOfOverdueAR = coveragePct,
                items = topAgents.Select(a => new ArReportAgentRankingItem
                {
                    code = a.code,
                    name = accountNames.TryGetValue(a.code, out var name) ? name : a.code,
                    current = a.current,
                    period1 = a.period1,
                    period2 = a.period2,
                    period3 = a.period3,
                    total = a.total,
                }).ToList(),
            };

            // ===== 4. agingByCurrency =====
            // 按账龄区间汇总，区分 CNY 本地金额和 USD 等值金额（invoice 维度）
            output.agingByCurrency = new List<ArReportAgingByCurrencyItem>
            {
                new ArReportAgingByCurrencyItem
                {
                    key = "current",
                    label = "Current",
                    cnyLocal = currentLocal,
                    usdEquivalent = currentAmt,
                },
                new ArReportAgingByCurrencyItem
                {
                    key = "period1",
                    label = "1 Period",
                    cnyLocal = period1Local,
                    usdEquivalent = period1Amt,
                },
                new ArReportAgingByCurrencyItem
                {
                    key = "period2",
                    label = "2 Period",
                    cnyLocal = period2Local,
                    usdEquivalent = period2Amt,
                },
                new ArReportAgingByCurrencyItem
                {
                    key = "period3",
                    label = "3+ Period",
                    cnyLocal = period3Local,
                    usdEquivalent = period3Amt,
                },
            };

            return output;
        }

        /// <summary>
        /// Net AR&amp;AP 匹配统计：按币种、匹配状态、AR账户分组统计
        /// </summary>
        public async Task<NetArApMatchingStatisticsOutput> GetNetArApMatchingStatistics(NetArApMatchingStatisticsInput input)
        {
            input ??= new NetArApMatchingStatisticsInput();

            var query = _repositoryService.NetArApMatchingRepository.GetAllReadonly();

            // 组织隔离
            var session = await _sessionManager.UserSession();
            var orgHeaderPk = session?.org_header_pk ?? "";
            if (!string.IsNullOrEmpty(orgHeaderPk))
                query = query.Where(x => x.sys_company == orgHeaderPk);

            // search_keyword: 模糊匹配 Account、Job Number、Vessel
            if (!string.IsNullOrWhiteSpace(input.search_keyword))
            {
                var keyword = input.search_keyword.Trim();
                query = query.Where(x =>
                    (x.nam_ar_account != null && x.nam_ar_account.Contains(keyword)) ||
                    (x.nam_ap_account != null && x.nam_ap_account.Contains(keyword)) ||
                    (x.nam_job_number != null && x.nam_job_number.Contains(keyword)) ||
                    (x.nam_flight_vessel_voyage != null && x.nam_flight_vessel_voyage.Contains(keyword)));
            }

            // ar_ap_type: AR/AP类型筛选
            if (!string.IsNullOrWhiteSpace(input.ar_ap_type) &&
                !string.Equals(input.ar_ap_type, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(input.ar_ap_type, "AR", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(x => x.nam_ar_account != null);
                else if (string.Equals(input.ar_ap_type, "AP", StringComparison.OrdinalIgnoreCase))
                    query = query.Where(x => x.nam_ap_account != null);
            }

            // transport_mode: 运输方式筛选
            if (!string.IsNullOrWhiteSpace(input.transport_mode) &&
                !string.Equals(input.transport_mode, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.nam_transport_mode == input.transport_mode);
            }

            // currency: 币种筛选
            if (!string.IsNullOrWhiteSpace(input.currency) &&
                !string.Equals(input.currency, "ALL", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x => x.nam_currency == input.currency);
            }

            // 按年份/周筛选（通过 CreationTime 范围）
            if (input.import_year.HasValue && input.import_week.HasValue)
            {
                var (weekStart, weekEnd) = GetWeekDateRange(input.import_year.Value, input.import_week.Value);
                query = query.Where(x => x.CreationTime >= weekStart && x.CreationTime < weekEnd);
            }

            var records = await query.ToListAsync();

            // 使用 local_amount（已按汇率转换为本地币种）汇总，避免不同币种金额直接相加
            var totalAr = records.Sum(x => x.nam_ar_local_amount) ?? 0;
            var totalAp = records.Sum(x => x.nam_ap_local_amount) ?? 0;

            var output = new NetArApMatchingStatisticsOutput
            {
                base_currency = "CNY",
                shipments_count = records.Count,
                total_ar = totalAr,
                total_ap = totalAp,
                net = totalAr - totalAp,
                currencies = records
                    .Where(x => !string.IsNullOrWhiteSpace(x.nam_currency))
                    .Select(x => x.nam_currency)
                    .Distinct()
                    .OrderBy(x => x)
                    .ToList(),
            };

            return output;
        }
    }
}