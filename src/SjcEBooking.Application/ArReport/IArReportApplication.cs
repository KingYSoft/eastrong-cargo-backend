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
    }
}