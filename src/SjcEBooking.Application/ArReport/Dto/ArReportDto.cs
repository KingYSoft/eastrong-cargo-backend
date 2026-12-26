using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.Common.Dto;

namespace SjcEBooking.Application.ArReport.Dto
{
    /// <summary>
    /// 单个上传文件输入
    /// </summary>
    public class ArReportFileInput
    {
        public string file_name { get; set; }
        public byte[] file_content { get; set; }
    }

    /// <summary>
    /// 上传识别结果输出
    /// </summary>
    public class ArReportUploadOutput
    {
        public int total_files { get; set; }
        public int recognized_files { get; set; }
        public int unrecognized_files { get; set; }
        public bool has_duplicate { get; set; }
        public string duplicate_message { get; set; }
        public List<ArReportFileRecognizeOutput> results { get; set; } = new List<ArReportFileRecognizeOutput>();

        /// <summary>
        /// 导入批次号（同一次上传共享）
        /// </summary>
        public string import_batch_no { get; set; }

        /// <summary>
        /// 导入年份
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// ISO周数（1-53）
        /// </summary>
        public int? import_week { get; set; }

        /// <summary>
        /// 周开始日期（周一）
        /// </summary>
        public DateTime? week_start_date { get; set; }

        /// <summary>
        /// 周结束日期（周日）
        /// </summary>
        public DateTime? week_end_date { get; set; }
    }

    /// <summary>
    /// 单个文件识别结果
    /// </summary>
    public class ArReportFileRecognizeOutput
    {
        public string file_name { get; set; }
        public bool is_recognized { get; set; }
        public string report_type { get; set; }
        public string target_table { get; set; }
        public string recognize_reason { get; set; }
        public bool is_duplicate { get; set; }
        public List<ArReportSheetOutput> sheets { get; set; } = new List<ArReportSheetOutput>();
        public ArReportSummaryOutput summary { get; set; }
        public string error_message { get; set; }
    }

    /// <summary>
    /// 关键汇总信息提取
    /// </summary>
    public class ArReportSummaryOutput
    {
        /// <summary>
        /// 账户代码
        /// </summary>
        public string account_code { get; set; }

        /// <summary>
        /// 账户名称
        /// </summary>
        public string account_name { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 总余额/总到期金额
        /// </summary>
        public string total_balance { get; set; }

        /// <summary>
        /// 过期金额
        /// </summary>
        public string overdue_amount { get; set; }

        /// <summary>
        /// 本地币种
        /// </summary>
        public string local_currency { get; set; }

        /// <summary>
        /// 本地币种等值总额
        /// </summary>
        public string local_total { get; set; }

        /// <summary>
        /// 交易总数
        /// </summary>
        public int transaction_count { get; set; }

        /// <summary>
        /// 银行SWIFT代码
        /// </summary>
        public string bank_swift { get; set; }

        /// <summary>
        /// 银行账号
        /// </summary>
        public string bank_account { get; set; }

        /// <summary>
        /// 银行名称
        /// </summary>
        public string bank_name { get; set; }

        /// <summary>
        /// 付款参考
        /// </summary>
        public string pay_ref { get; set; }

        /// <summary>
        /// 标准付款条款
        /// </summary>
        public string std_terms { get; set; }

        /// <summary>
        /// DSB付款条款
        /// </summary>
        public string dsb_terms { get; set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int page_count { get; set; }

        /// <summary>
        /// 邮寄付款地址
        /// </summary>
        public string mail_payment_address { get; set; }

        /// <summary>
        /// AR交易数
        /// </summary>
        public int ar_count { get; set; }

        /// <summary>
        /// AP交易数
        /// </summary>
        public int ap_count { get; set; }

        /// <summary>
        /// 涉及账户数
        /// </summary>
        public int unique_accounts { get; set; }
    }

    /// <summary>
    /// Sheet解析结果
    /// </summary>
    public class ArReportSheetOutput
    {
        public string sheet_name { get; set; }
        public int row_count { get; set; }
        public int column_count { get; set; }
        public List<Dictionary<string, object>> preview_data { get; set; } = new List<Dictionary<string, object>>();
        public bool is_config_sheet { get; set; }

        /// <summary>
        /// 完整数据行（仅数据Sheet，非配置Sheet）
        /// 每行是一个字典，key为列名，value为单元格值
        /// </summary>
        public List<Dictionary<string, object>> full_data { get; set; } = new List<Dictionary<string, object>>();

        /// <summary>
        /// 列头映射（列序号→列名）
        /// </summary>
        public Dictionary<int, string> column_headers { get; set; } = new Dictionary<int, string>();

        /// <summary>
        /// 数据起始行号（表头之后的第一个数据行）
        /// </summary>
        public int data_start_row { get; set; }

        /// <summary>
        /// 非空数据行数
        /// </summary>
        public int non_empty_row_count { get; set; }
    }

    /// <summary>
    /// 上传历史分页查询输入
    /// </summary>
    public class ArImportLogQueryInput : QueryPageInput
    {
        /// <summary>
        /// 导入年份筛选
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// 导入周数筛选
        /// </summary>
        public int? import_week { get; set; }

        /// <summary>
        /// 导入状态筛选
        /// </summary>
        public string import_status { get; set; }

        /// <summary>
        /// 批次号筛选
        /// </summary>
        public string import_batch_no { get; set; }
    }

    /// <summary>
    /// 上传历史分页查询输出
    /// </summary>
    public class ArImportLogQueryOutput : PagedResultDto<ArImportLogDto>
    {
        public ArImportLogQueryOutput() { }

        public ArImportLogQueryOutput(int totalCount, IReadOnlyList<ArImportLogDto> items)
            : base(totalCount, items) { }
    }

    /// <summary>
    /// 上传历史记录DTO
    /// </summary>
    public class ArImportLogDto
    {
        public long Id { get; set; }
        public string pk { get; set; }
        public string import_batch_no { get; set; }
        public int? import_year { get; set; }
        public int? import_week { get; set; }
        public DateTime? upload_date { get; set; }
        public int? main_details_rows { get; set; }
        public int? statement_rows { get; set; }
        public int? outstanding_ar_rows { get; set; }
        public int? net_ar_ap_rows { get; set; }
        public int? detail_rows { get; set; }
        public string operator_name { get; set; }
        public string import_status { get; set; }
        public string error_message { get; set; }
        public int is_active { get; set; }
        public string create_user { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ========== AR_PROFILE 分页查询 ==========

    public class ArProfileQueryInput : QueryPageInput
    {
        public string org_detail { get; set; }
        public string arp_std_terms { get; set; }
        public string arp_credit_approved { get; set; }
        public string arp_credit_on_hold { get; set; }
        public int? import_year { get; set; }
        public int? import_week { get; set; }
    }

    public class ArProfileQueryOutput : PagedResultDto<ArProfileDto>
    {
        public ArProfileQueryOutput() { }
        public ArProfileQueryOutput(int totalCount, IReadOnlyList<ArProfileDto> items)
            : base(totalCount, items) { }
    }

    public class ArProfileDto
    {
        public long Id { get; set; }
        public string pk { get; set; }
        public string org_detail { get; set; }
        public string org_header { get; set; }
        public string arp_unloco { get; set; }
        public string arp_account_group { get; set; }
        public string arp_account_relationship { get; set; }
        public string arp_category { get; set; }
        public string arp_pay_to_override { get; set; }
        public string arp_multi_currency_pay { get; set; }
        public string arp_tax { get; set; }
        public decimal? arp_adjusted_credit_limit { get; set; }
        public string arp_use_settlement_group_limit { get; set; }
        public string arp_credit_approved { get; set; }
        public string arp_credit_on_hold { get; set; }
        public string arp_review_due { get; set; }
        public string ar_settlement_group { get; set; }
        public string ar_debtor_group { get; set; }
        public string arp_std_terms { get; set; }
        public string arp_dsb_terms { get; set; }
        public string arp_dsb_as_std_under { get; set; }
        public string arp_statement_pack { get; set; }
        public string arp_whs_inwards { get; set; }
        public string arp_whs_out { get; set; }
        public string arp_whs_calc_method { get; set; }
        public string arp_agreed_payment_method { get; set; }
        public int is_active { get; set; }
        public string create_user { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ========== SOA_RECORD 分页查询 ==========

    public class SoaRecordQueryInput : QueryPageInput
    {
        public string soa_account { get; set; }
        public string soa_currency { get; set; }
        public string soa_status { get; set; }
        public int? import_year { get; set; }
        public int? import_week { get; set; }

    }

    public class SoaRecordQueryOutput : PagedResultDto<SoaRecordDto>
    {
        public SoaRecordQueryOutput() { }
        public SoaRecordQueryOutput(int totalCount, IReadOnlyList<SoaRecordDto> items)
            : base(totalCount, items) { }
    }

    public class SoaRecordDto
    {
        public long Id { get; set; }
        public string pk { get; set; }
        public string org_detail { get; set; }
        public string org_header { get; set; }
        public string soa_account { get; set; }
        public string soa_currency { get; set; }
        public string soa_date { get; set; }
        public string soa_cutoff_date { get; set; }
        public string soa_std_terms { get; set; }
        public string soa_dsb_terms { get; set; }
        public decimal? soa_total_balance { get; set; }
        public decimal? soa_overdue_amount { get; set; }
        public int soa_page_count { get; set; }
        public string soa_bank_swift { get; set; }
        public string soa_bank_account { get; set; }
        public string soa_bank_name { get; set; }
        public string soa_bank_pay_ref { get; set; }
        public string soa_mail_payment_address { get; set; }
        public string soa_status { get; set; }
        public string sys_company { get; set; }
        public string create_user { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ========== AR_AGING_SUMMARY 分页查询 ==========

    public class ArAgingSummaryQueryInput : QueryPageInput
    {
        public string aas_account_code { get; set; }
        public string aas_invoice_currency { get; set; }
        public string aas_local_currency { get; set; }
        public string aas_aging_method { get; set; }
        public string aas_period { get; set; }
        public int? import_year { get; set; }
        public int? import_week { get; set; }
    }

    public class ArAgingSummaryQueryOutput : PagedResultDto<ArAgingSummaryDto>
    {
        public ArAgingSummaryQueryOutput() { }
        public ArAgingSummaryQueryOutput(int totalCount, IReadOnlyList<ArAgingSummaryDto> items)
            : base(totalCount, items) { }
    }

    public class ArAgingSummaryDto
    {
        public long Id { get; set; }
        public string pk { get; set; }
        public string tth_pk { get; set; }
        public string org_detail { get; set; }
        public string aas_account_code { get; set; }
        public string aas_invoice_currency { get; set; }
        public string aas_local_currency { get; set; }
        public decimal? aas_exchange_rate { get; set; }
        public string aas_aging_method { get; set; }
        public string aas_period { get; set; }
        public decimal? aas_invoice_amount { get; set; }
        public decimal? aas_current_inv { get; set; }
        public decimal? aas_1_period_inv { get; set; }
        public decimal? aas_2_period_inv { get; set; }
        public decimal? aas_3_period_inv { get; set; }
        public decimal? aas_3plus_period_inv { get; set; }
        public decimal? aas_not_due_inv { get; set; }
        public decimal? aas_current_local { get; set; }
        public decimal? aas_1_period_local { get; set; }
        public decimal? aas_2_period_local { get; set; }
        public decimal? aas_3_period_local { get; set; }
        public decimal? aas_3plus_period_local { get; set; }
        public decimal? aas_not_due_local { get; set; }
        public decimal? aas_local_equivalent { get; set; }
        public decimal? aas_overdue_inv { get; set; }
        public decimal? aas_overdue_local { get; set; }

        /// <summary>
        /// 账户名称（代理名称）
        /// </summary>
        public string aas_account_name { get; set; }

        /// <summary>
        /// 发票号/交易号
        /// </summary>
        public string aas_invoice_no { get; set; }

        /// <summary>
        /// Job Number（工作号）
        /// </summary>
        public string aas_job_number { get; set; }

        /// <summary>
        /// House Ref（提单号）
        /// </summary>
        public string aas_house_ref { get; set; }

        /// <summary>
        /// 发票日期
        /// </summary>
        public DateTime? aas_invoice_date { get; set; }

        /// <summary>
        /// 到期日
        /// </summary>
        public DateTime? aas_due_date { get; set; }

        /// <summary>
        /// 账龄天数
        /// </summary>
        public int? aas_aging_days { get; set; }

        /// <summary>
        /// 账龄区间：current / period1 / period2 / period3
        /// </summary>
        public string aas_aging_bucket { get; set; }

        /// <summary>
        /// 分支机构代码
        /// </summary>
        public string aas_branch { get; set; }

        public string create_user { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ========== NET_AR_AP_MATCHING 分页查询 ==========

    public class NetArApMatchingQueryInput : QueryPageInput
    {
        /// <summary>
        /// 搜索关键词，支持按客户名称(Account)、业务单号(Job Number)、船名(Vessel)模糊搜索
        /// </summary>
        public string search_keyword { get; set; }

        /// <summary>
        /// AR/AP类型筛选："ALL"、"AR"、"AP"
        /// </summary>
        public string ar_ap_type { get; set; }

        /// <summary>
        /// 运输方式筛选："ALL"、"OCEAN"、"AIR"等
        /// </summary>
        public string transport_mode { get; set; }

        /// <summary>
        /// 币种筛选："ALL"、"CNY"、"USD"等
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 年份筛选
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// ISO周数筛选
        /// </summary>
        public int? import_week { get; set; }
    }

    public class NetArApMatchingQueryOutput : PagedResultDto<NetArApMatchingDto>
    {
        public NetArApMatchingQueryOutput() { }
        public NetArApMatchingQueryOutput(int totalCount, IReadOnlyList<NetArApMatchingDto> items)
            : base(totalCount, items) { }
    }

    public class NetArApMatchingDto
    {
        public long Id { get; set; }
        public string pk { get; set; }
        public string ar_tth_pk { get; set; }
        public string ap_tth_pk { get; set; }
        public string nam_ar_account { get; set; }
        public string nam_ap_account { get; set; }
        public string nam_currency { get; set; }
        public decimal? nam_ar_invoice_amount { get; set; }
        public decimal? nam_ap_invoice_amount { get; set; }
        public decimal? nam_net_amount { get; set; }
        public decimal? nam_ar_exchange_rate { get; set; }
        public decimal? nam_ap_exchange_rate { get; set; }
        public decimal? nam_ar_local_amount { get; set; }
        public decimal? nam_ap_local_amount { get; set; }
        public decimal? nam_net_local_amount { get; set; }
        public string nam_job_number { get; set; }
        public string nam_house { get; set; }
        public string nam_master { get; set; }
        public string nam_transport_mode { get; set; }
        public string nam_flight_vessel_voyage { get; set; }
        /// <summary>
        /// 预计开船/离港时间
        /// </summary>
        public DateTime? nam_etd { get; set; }
        /// <summary>
        /// 开票日期
        /// </summary>
        public DateTime? nam_invoice_date { get; set; }
        /// <summary>
        /// 运输/业务类型
        /// </summary>
        public string nam_type { get; set; }
        /// <summary>
        /// 交易号/关联单据号
        /// </summary>
        public string nam_transaction_no { get; set; }
        public string nam_match_status { get; set; }
        public string nam_match_date { get; set; }
        public string sys_company { get; set; }
        public string create_user { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ========== 综合统计面板 ==========

    /// <summary>
    /// 统计面板查询输入（可选按年份/周数筛选）
    /// </summary>
    public class ArReportStatisticsInput
    {
        /// <summary>
        /// 年份筛选（不传则统计全部）
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// ISO周数筛选（不传则统计全部）
        /// </summary>
        public int? import_week { get; set; }

        /// <summary>
        /// 月份筛选，格式 YYYY-MM（如 "2026-10"）
        /// 对应该月的数据范围，与 import_year/import_week 叠加生效
        /// </summary>
        public string period { get; set; }

        /// <summary>
        /// 币种多选筛选（如 ["CNY", "USD", "EUR", "HKD"]）
        /// 筛选 SOA_RECORD.soa_currency / AR_AGING_SUMMARY.aas_invoice_currency / NET_AR_AP_MATCHING.nam_currency
        /// </summary>
        public List<string> currencies { get; set; }

        /// <summary>
        /// 分支筛选（"ALL" 或具体分支代码如 "SHA"，通过 ORG_DETAIL.controlling_branch 关联）
        /// </summary>
        public string branch { get; set; }

        /// <summary>
        /// 账龄分析方法筛选（如 "INVOICE_DATE"，筛选 AR_AGING_SUMMARY.aas_aging_method）
        /// </summary>
        public string aging_method { get; set; }

        /// <summary>
        /// 分组方式：AGENT（默认）, currency, branch, aging_method
        /// </summary>
        public string group_by { get; set; }

    }

    /// <summary>
    /// 首页统计面板输出
    /// </summary>
    public class ArReportStatisticsOutput
    {
        /// <summary>
        /// 元数据（周期、币种、环比变化）
        /// </summary>
        public ArReportStatisticsMeta meta { get; set; } = new ArReportStatisticsMeta();

        /// <summary>
        /// 总到期金额汇总（含账龄分桶）
        /// </summary>
        public ArReportStatisticsSummary summary { get; set; } = new ArReportStatisticsSummary();

        /// <summary>
        /// 代理/客户排名（Top N）
        /// </summary>
        public ArReportAgentRanking agentRanking { get; set; } = new ArReportAgentRanking();

        /// <summary>
        /// 按账龄区间汇总的币种维度金额
        /// </summary>
        public List<ArReportAgingByCurrencyItem> agingByCurrency { get; set; } = new List<ArReportAgingByCurrencyItem>();
    }

    /// <summary>
    /// 统计面板元数据
    /// </summary>
    public class ArReportStatisticsMeta
    {
        /// <summary>
        /// 当前周期（YYYYWW 或 YYYYMM 格式）
        /// </summary>
        public string period { get; set; }

        /// <summary>
        /// 基础币种（默认 CNY）
        /// </summary>
        public string baseCurrency { get; set; }

        /// <summary>
        /// 汇率日期（与 period 同格式）
        /// </summary>
        public string exchangeRateDate { get; set; }

        /// <summary>
        /// 环比变化百分比
        /// </summary>
        public decimal? momChangePct { get; set; }

        /// <summary>
        /// 环比变化方向（"up" 或 "down"）
        /// </summary>
        public string momDirection { get; set; }
    }

    /// <summary>
    /// 总到期金额汇总
    /// </summary>
    public class ArReportStatisticsSummary
    {
        /// <summary>
        /// 总到期金额（发票币种合计）
        /// </summary>
        public decimal totalDue { get; set; }

        /// <summary>
        /// 本地 CNY 等值金额
        /// </summary>
        public decimal localCnyEquivalent { get; set; }

        /// <summary>
        /// 账龄分桶列表（4个桶）
        /// </summary>
        public List<ArReportSummaryBucket> buckets { get; set; } = new List<ArReportSummaryBucket>();
    }

    /// <summary>
    /// 账龄分桶单项
    /// </summary>
    public class ArReportSummaryBucket
    {
        /// <summary>
        /// 桶标识：current, period1, period2, period3
        /// </summary>
        public string key { get; set; }

        /// <summary>
        /// 桶显示标签
        /// </summary>
        public string label { get; set; }

        /// <summary>
        /// 天数范围描述
        /// </summary>
        public string days { get; set; }

        /// <summary>
        /// 该桶金额
        /// </summary>
        public decimal amount { get; set; }

        /// <summary>
        /// 占总金额的百分比
        /// </summary>
        public decimal ratioPct { get; set; }
    }

    /// <summary>
    /// 代理/客户排名
    /// </summary>
    public class ArReportAgentRanking
    {
        /// <summary>
        /// 排名数量（Top N）
        /// </summary>
        public int topN { get; set; }

        /// <summary>
        /// Top N 覆盖的逾期 AR 占比
        /// </summary>
        public decimal coveragePctOfOverdueAR { get; set; }

        /// <summary>
        /// 排名列表
        /// </summary>
        public List<ArReportAgentRankingItem> items { get; set; } = new List<ArReportAgentRankingItem>();
    }

    /// <summary>
    /// 代理排名单项
    /// </summary>
    public class ArReportAgentRankingItem
    {
        /// <summary>
        /// 代理/客户代码
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 代理/客户名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 当期（未到期）金额
        /// </summary>
        public decimal current { get; set; }

        /// <summary>
        /// 1期（1-30天）金额
        /// </summary>
        public decimal period1 { get; set; }

        /// <summary>
        /// 2期（31-60天）金额
        /// </summary>
        public decimal period2 { get; set; }

        /// <summary>
        /// 3期以上（61+天）金额
        /// </summary>
        public decimal period3 { get; set; }

        /// <summary>
        /// 总金额
        /// </summary>
        public decimal total { get; set; }
    }

    /// <summary>
    /// 按账龄区间汇总的币种维度金额
    /// </summary>
    public class ArReportAgingByCurrencyItem
    {
        /// <summary>
        /// 桶标识：current, period1, period2, period3
        /// </summary>
        public string key { get; set; }

        /// <summary>
        /// 桶显示标签
        /// </summary>
        public string label { get; set; }

        /// <summary>
        /// CNY 本地金额
        /// </summary>
        public decimal cnyLocal { get; set; }

        /// <summary>
        /// USD 等值金额
        /// </summary>
        public decimal usdEquivalent { get; set; }
    }

    // ========== NET_AR_AP_MATCHING 统计 ==========

    /// <summary>
    /// Net AR&amp;AP 匹配统计查询输入
    /// </summary>
    public class NetArApMatchingStatisticsInput
    {
        /// <summary>
        /// 搜索关键词，支持按客户名称(Account)、业务单号(Job Number)、船名(Vessel)模糊搜索
        /// </summary>
        public string search_keyword { get; set; }

        /// <summary>
        /// AR/AP类型筛选："ALL"、"AR"、"AP"
        /// </summary>
        public string ar_ap_type { get; set; }

        /// <summary>
        /// 运输方式筛选："ALL"、"OCEAN"、"AIR"等
        /// </summary>
        public string transport_mode { get; set; }

        /// <summary>
        /// 币种筛选："ALL"、"CNY"、"USD"等
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 年份筛选
        /// </summary>
        public int? import_year { get; set; }

        /// <summary>
        /// ISO周数筛选
        /// </summary>
        public int? import_week { get; set; }
    }

    /// <summary>
    /// Net AR&amp;AP 匹配统计输出
    /// </summary>
    public class NetArApMatchingStatisticsOutput
    {
        /// <summary>
        /// 统计基准币种
        /// </summary>
        public string base_currency { get; set; }

        /// <summary>
        /// 运单数（总记录数）
        /// </summary>
        public int shipments_count { get; set; }

        /// <summary>
        /// AR总额（已转换为基准币种）
        /// </summary>
        public decimal? total_ar { get; set; }

        /// <summary>
        /// AP总额（已转换为基准币种）
        /// </summary>
        public decimal? total_ap { get; set; }

        /// <summary>
        /// 净额（total_ar - total_ap）
        /// </summary>
        public decimal? net { get; set; }

        /// <summary>
        /// 涉及的币种列表
        /// </summary>
        public List<string> currencies { get; set; } = new List<string>();
    }

    /// <summary>
    /// 单个分组的统计项
    /// </summary>
    public class NetArApMatchingStatisticsItem
    {
        /// <summary>
        /// 币种
        /// </summary>
        public string nam_currency { get; set; }

        /// <summary>
        /// 匹配状态
        /// </summary>
        public string nam_match_status { get; set; }

        /// <summary>
        /// AR账户
        /// </summary>
        public string nam_ar_account { get; set; }

        /// <summary>
        /// 记录数
        /// </summary>
        public int record_count { get; set; }

        /// <summary>
        /// AR发票金额合计
        /// </summary>
        public decimal? total_ar_invoice_amount { get; set; }

        /// <summary>
        /// AP发票金额合计
        /// </summary>
        public decimal? total_ap_invoice_amount { get; set; }

        /// <summary>
        /// 净额合计
        /// </summary>
        public decimal? total_net_amount { get; set; }

        /// <summary>
        /// AR本地金额合计
        /// </summary>
        public decimal? total_ar_local_amount { get; set; }

        /// <summary>
        /// AP本地金额合计
        /// </summary>
        public decimal? total_ap_local_amount { get; set; }

        /// <summary>
        /// 净额本地合计
        /// </summary>
        public decimal? total_net_local_amount { get; set; }
    }



}
