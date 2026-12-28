using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.ArReport.Dto;

namespace SjcEBooking.Application.ArReport
{
    /// <summary>
    /// AR报表文件上传与识别接口
    /// 支持上传4种Excel文件：Main Details, Statement of Account, Outstanding AR, Net AR&amp;AP
    /// </summary>
    public interface IArReportApplication : ISjcEBookingApplicationBase
    {
        /// <summary>
        /// 上传并识别多个AR报表Excel文件
        /// 返回每个文件的识别结果和解析数据
        /// 周期参数优先级: week字符串 > import_year/import_week > 自动计算当前ISO周
        /// week 参数格式: "Week 51 (Dec 14 – Dec 20)"
        /// </summary>
        Task<ArReportUploadOutput> UploadAndRecognize(
            List<ArReportFileInput> files,
            string week = null,
            int? import_year = null,
            int? import_week = null);

        /// <summary>
        /// 分页查询上传历史记录
        /// </summary>
        Task<ArImportLogQueryOutput> QueryImportLog(ArImportLogQueryInput input);

        /// <summary>
        /// 分页查询 AR_PROFILE（AR账户扩展配置）数据
        /// </summary>
        Task<ArProfileQueryOutput> QueryArProfile(ArProfileQueryInput input);

        /// <summary>
        /// 分页查询 SOA_RECORD（对账单记录）数据
        /// </summary>
        Task<SoaRecordQueryOutput> QuerySoaRecord(SoaRecordQueryInput input);

        /// <summary>
        /// 分页查询 AR_AGING_SUMMARY（AR账龄汇总）数据
        /// </summary>
        Task<ArAgingSummaryQueryOutput> QueryArAgingSummary(ArAgingSummaryQueryInput input);

        /// <summary>
        /// 分页查询 NET_AR_AP_MATCHING（AR/AP净额匹配）数据
        /// </summary>
        Task<NetArApMatchingQueryOutput> QueryNetArApMatching(NetArApMatchingQueryInput input);

        /// <summary>
        /// 导出上传历史记录为Excel
        /// </summary>
        Task<byte[]> ExportImportLog(ArImportLogQueryInput input);

        /// <summary>
        /// 导出 AR_PROFILE 数据为Excel
        /// </summary>
        Task<byte[]> ExportArProfile(ArProfileQueryInput input);

        /// <summary>
        /// 导出 SOA_RECORD 数据为Excel
        /// </summary>
        Task<byte[]> ExportSoaRecord(SoaRecordQueryInput input);

        /// <summary>
        /// 导出 AR_AGING_SUMMARY 数据为Excel
        /// </summary>
        Task<byte[]> ExportArAgingSummary(ArAgingSummaryQueryInput input);

        /// <summary>
        /// 导出 NET_AR_AP_MATCHING 数据为Excel
        /// </summary>
        Task<byte[]> ExportNetArApMatching(NetArApMatchingQueryInput input);

        /// <summary>
        /// 首页统计面板：meta + summary + agentRanking + agingByCurrency
        /// 支持 period(YYYY-MM)、currencies(多选)、branch、aging_method、group_by 筛选参数
        /// </summary>
        Task<ArReportStatisticsOutput> GetStatistics(ArReportStatisticsInput input);

        /// <summary>
        /// Net AR&amp;AP 匹配统计：按币种、匹配状态、AR账户分组统计
        /// 可选按 import_year/import_week 筛选
        /// </summary>
        Task<NetArApMatchingStatisticsOutput> GetNetArApMatchingStatistics(NetArApMatchingStatisticsInput input);
    }
}