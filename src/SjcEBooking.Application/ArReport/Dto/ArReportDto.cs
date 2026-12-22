using System;
using System.Collections.Generic;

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
}