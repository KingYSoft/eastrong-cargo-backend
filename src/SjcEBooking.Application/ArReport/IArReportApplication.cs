using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services.Dto;
using SjcEBooking.Application.ArReport.Dto;

namespace SjcEBooking.Application.ArReport
{
    /// <summary>
    /// AR报表文件上传与识别接口
    /// 支持上传4种Excel文件：Main Details, Statement of Account, Outstanding AR, Net AR&AP
    /// </summary>
    public interface IArReportApplication : ISjcEBookingApplicationBase
    {
        /// <summary>
        /// 上传并识别多个AR报表Excel文件
        /// 返回每个文件的识别结果和解析数据
        /// import_year/import_week 不传时自动计算当前ISO周
        /// </summary>
        Task<ArReportUploadOutput> UploadAndRecognize(
            List<ArReportFileInput> files,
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
    }
}