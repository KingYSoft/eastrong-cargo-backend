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
        public string create_user { get; set; }
        public DateTime CreationTime { get; set; }
    }

    // ========== NET_AR_AP_MATCHING 分页查询 ==========

    public class NetArApMatchingQueryInput : QueryPageInput
    {
        public string nam_ar_account { get; set; }
        public string nam_ap_account { get; set; }
        public string nam_currency { get; set; }
        public string nam_match_status { get; set; }
        public string nam_job_number { get; set; }
        public int? import_year { get; set; }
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
        /// 时间段筛选：lastMonth, last3Months, thisYear, lastYear, all
        /// 与 import_year/import_week 叠加生效
        /// </summary>
        public string period { get; set; }

        /// <summary>
        /// 币种筛选（如 USD, CNY 等）
        /// 筛选 SOA_RECORD.soa_currency / AR_AGING_SUMMARY.aas_invoice_currency / NET_AR_AP_MATCHING.nam_currency
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 分支筛选（通过 ORG_DETAIL.controlling_branch 关联）
        /// </summary>
        public string branch { get; set; }

        /// <summary>
        /// 账龄分析方法筛选（筛选 AR_AGING_SUMMARY.aas_aging_method）
        /// </summary>
        public string aging_method { get; set; }

        /// <summary>
        /// 分组方式：week（默认）, currency, branch, aging_method
        /// </summary>
        public string group_by { get; set; }

    }

    /// <summary>
    /// 综合统计面板输出
    /// </summary>
    public class ArReportStatisticsOutput
    {
        /// <summary>
        /// 导入汇总
        /// </summary>
        public ArReportImportSummary import_summary { get; set; } = new ArReportImportSummary();

        /// <summary>
        /// 按周统计列表
        /// </summary>
        public List<ArReportWeeklyStatistics> weekly_statistics { get; set; } = new List<ArReportWeeklyStatistics>();

        /// <summary>
        /// 金额汇总
        /// </summary>
        public ArReportAmountSummary amount_summary { get; set; } = new ArReportAmountSummary();

        /// <summary>
        /// Outstanding by Agent (Top 12) — 按客户排名的未结账款
        /// </summary>
        public List<ArReportOutstandingByAgentItem> outstanding_by_agent { get; set; } = new();

        /// <summary>
        /// Aging Buckets by Currency — 按币种分组的账龄区间
        /// </summary>
        public List<ArReportAgingBucketsByCurrencyItem> aging_buckets_by_currency { get; set; } = new();
    }

    /// <summary>
    /// 导入汇总统计
    /// </summary>
    public class ArReportImportSummary
    {
        /// <summary>
        /// 总导入次数
        /// </summary>
        public int total_import_count { get; set; }

        /// <summary>
        /// Main Details 总行数
        /// </summary>
        public int total_main_details_rows { get; set; }

        /// <summary>
        /// Statement of Account 总行数
        /// </summary>
        public int total_statement_rows { get; set; }

        /// <summary>
        /// Outstanding AR 总行数
        /// </summary>
        public int total_outstanding_ar_rows { get; set; }

        /// <summary>
        /// Net AR&AP 总行数
        /// </summary>
        public int total_net_ar_ap_rows { get; set; }

        /// <summary>
        /// 总明细行数
        /// </summary>
        public int total_detail_rows { get; set; }

        /// <summary>
        /// AR_PROFILE 记录总数
        /// </summary>
        public int ar_profile_count { get; set; }

        /// <summary>
        /// SOA_RECORD 记录总数
        /// </summary>
        public int soa_record_count { get; set; }

        /// <summary>
        /// AR_AGING_SUMMARY 记录总数
        /// </summary>
        public int ar_aging_summary_count { get; set; }

        /// <summary>
        /// NET_AR_AP_MATCHING 记录总数
        /// </summary>
        public int net_ar_ap_matching_count { get; set; }

        /// <summary>
        /// 最新导入批次号
        /// </summary>
        public string latest_import_batch_no { get; set; }

        /// <summary>
        /// 最新上传日期
        /// </summary>
        public DateTime? latest_upload_date { get; set; }
    }

    /// <summary>
    /// 按周统计
    /// </summary>
    public class ArReportWeeklyStatistics
    {
        /// <summary>
        /// 导入年份
        /// </summary>
        public int import_year { get; set; }

        /// <summary>
        /// ISO周数
        /// </summary>
        public int import_week { get; set; }

        /// <summary>
        /// 该周导入次数
        /// </summary>
        public int import_count { get; set; }

        /// <summary>
        /// Main Details 总行数
        /// </summary>
        public int main_details_rows { get; set; }

        /// <summary>
        /// Statement of Account 总行数
        /// </summary>
        public int statement_rows { get; set; }

        /// <summary>
        /// Outstanding AR 总行数
        /// </summary>
        public int outstanding_ar_rows { get; set; }

        /// <summary>
        /// Net AR&AP 总行数
        /// </summary>
        public int net_ar_ap_rows { get; set; }

        /// <summary>
        /// 总明细行数
        /// </summary>
        public int detail_rows { get; set; }
    }

    // ========== NET_AR_AP_MATCHING 统计 ==========

    /// <summary>
    /// Net AR&AP 匹配统计查询输入
    /// 按币种、匹配状态、AR账户三个条件筛选并分组统计
    /// </summary>
    public class NetArApMatchingStatisticsInput
    {
        /// <summary>
        /// 币种筛选
        /// </summary>
        public string nam_currency { get; set; }

        /// <summary>
        /// 匹配状态筛选
        /// </summary>
        public string nam_match_status { get; set; }

        /// <summary>
        /// AR账户筛选
        /// </summary>
        public string nam_ar_account { get; set; }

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
    /// Net AR&AP 匹配统计输出
    /// </summary>
    public class NetArApMatchingStatisticsOutput
    {
        /// <summary>
        /// 按币种+匹配状态+AR账户分组的统计列表
        /// </summary>
        public List<NetArApMatchingStatisticsItem> items { get; set; } = new List<NetArApMatchingStatisticsItem>();

        /// <summary>
        /// 总记录数
        /// </summary>
        public int total_count { get; set; }

        /// <summary>
        /// AR发票金额总计
        /// </summary>
        public decimal? total_ar_invoice_amount { get; set; }

        /// <summary>
        /// AP发票金额总计
        /// </summary>
        public decimal? total_ap_invoice_amount { get; set; }

        /// <summary>
        /// 净额总计
        /// </summary>
        public decimal? total_net_amount { get; set; }

        /// <summary>
        /// AR本地金额总计
        /// </summary>
        public decimal? total_ar_local_amount { get; set; }

        /// <summary>
        /// AP本地金额总计
        /// </summary>
        public decimal? total_ap_local_amount { get; set; }

        /// <summary>
        /// 净额本地总计
        /// </summary>
        public decimal? total_net_local_amount { get; set; }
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

    /// <summary>
    /// 金额汇总统计
    /// </summary>
    public class ArReportAmountSummary
    {
        /// <summary>
        /// SOA 总余额合计
        /// </summary>
        public decimal? total_soa_balance { get; set; }

        /// <summary>
        /// SOA 过期金额合计
        /// </summary>
        public decimal? total_soa_overdue { get; set; }

        /// <summary>
        /// AR 发票金额合计
        /// </summary>
        public decimal? total_ar_invoice_amount { get; set; }

        /// <summary>
        /// AR 过期发票金额合计
        /// </summary>
        public decimal? total_ar_overdue_inv { get; set; }

        /// <summary>
        /// AR 本地等值合计
        /// </summary>
        public decimal? total_ar_local_equivalent { get; set; }

        /// <summary>
        /// AR/AP - AR 发票金额合计
        /// </summary>
        public decimal? total_net_ar_invoice_amount { get; set; }

        /// <summary>
        /// AR/AP - AP 发票金额合计
        /// </summary>
        public decimal? total_net_ap_invoice_amount { get; set; }

        /// <summary>
        /// AR/AP - 净额合计
        /// </summary>
        public decimal? total_net_amount { get; set; }

        /// <summary>
        /// AR/AP - AR 本地金额合计
        /// </summary>
        public decimal? total_net_ar_local_amount { get; set; }

        /// <summary>
        /// AR/AP - AP 本地金额合计
        /// </summary>
        public decimal? total_net_ap_local_amount { get; set; }

        /// <summary>
        /// AR/AP - 净额本地合计
        /// </summary>
        public decimal? total_net_local_amount { get; set; }
    }

    /// <summary>
    /// Outstanding by Agent 单项 — 按客户排名的未结账款
    /// </summary>
    public class ArReportOutstandingByAgentItem
    {
        /// <summary>
        /// 客户/代理代码
        /// </summary>
        public string account_code { get; set; }

        /// <summary>
        /// 币种
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 未结发票金额
        /// </summary>
        public decimal? outstanding_inv { get; set; }

        /// <summary>
        /// 未结本地等值金额
        /// </summary>
        public decimal? outstanding_local { get; set; }
    }

    /// <summary>
    /// Aging Buckets by Currency 单项 — 按币种分组的账龄区间
    /// </summary>
    public class ArReportAgingBucketsByCurrencyItem
    {
        /// <summary>
        /// 发票币种
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 本地币种
        /// </summary>
        public string local_currency { get; set; }

        // ===== Invoice 维度 =====

        /// <summary>
        /// Current — 当期发票金额
        /// </summary>
        public decimal? current_inv { get; set; }

        /// <summary>
        /// 1 Period — 1期发票金额
        /// </summary>
        public decimal? period_1_inv { get; set; }

        /// <summary>
        /// 2 Periods — 2期发票金额
        /// </summary>
        public decimal? period_2_inv { get; set; }

        /// <summary>
        /// 3 Periods — 3期发票金额
        /// </summary>
        public decimal? period_3_inv { get; set; }

        /// <summary>
        /// 3+ Periods — 3期以上发票金额
        /// </summary>
        public decimal? period_3plus_inv { get; set; }

        /// <summary>
        /// Not Due — 未到期发票金额
        /// </summary>
        public decimal? not_due_inv { get; set; }

        // ===== Local 维度 =====

        /// <summary>
        /// Current — 当期本地金额
        /// </summary>
        public decimal? current_local { get; set; }

        /// <summary>
        /// 1 Period — 1期本地金额
        /// </summary>
        public decimal? period_1_local { get; set; }

        /// <summary>
        /// 2 Periods — 2期本地金额
        /// </summary>
        public decimal? period_2_local { get; set; }

        /// <summary>
        /// 3 Periods — 3期本地金额
        /// </summary>
        public decimal? period_3_local { get; set; }

        /// <summary>
        /// 3+ Periods — 3期以上本地金额
        /// </summary>
        public decimal? period_3plus_local { get; set; }

        /// <summary>
        /// Not Due — 未到期本地金额
        /// </summary>
        public decimal? not_due_local { get; set; }
    }

}