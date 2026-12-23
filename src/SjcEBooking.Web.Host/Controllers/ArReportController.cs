using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Facade;
using Facade.Core.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.ArReport;
using SjcEBooking.Application.ArReport.Dto;
using SjcEBooking.Web.Core.Controllers;

namespace SjcEBooking.Web.Host.Controllers
{
    /// <summary>
    /// AR报表文件上传与识别接口
    /// 支持上传1~4个Excel文件，自动识别每个文件的报表类型并解析数据
    /// 每种报表类型只允许上传一个文件，不允许重复
    /// </summary>
    [Route("ar-report")]
    public class ArReportController : SjcEBookingControllerBase
    {
        private readonly IArReportApplication _arReportApplication;

        public ArReportController(IArReportApplication arReportApplication)
        {
            _arReportApplication = arReportApplication;
        }

        /// <summary>
        /// 上传AR报表Excel文件（1~4个），自动识别每个文件的报表类型并解析数据
        /// 支持的文件类型（每种只能上传一个）:
        ///   - Main Details.xlsx → ar_profile
        ///   - Statement of Account.xlsx → soa_record
        ///   - Outstanding AR in Invoice Currency.xlsx → ar_aging_summary
        ///   - Net AR&amp;AP Outstanding Transactions.xlsx → net_ar_ap_matching
        /// 周期参数优先级: week字符串 > import_year/import_week > 自动计算当前ISO周
        /// week 参数格式: "Week 51 (Dec 14 – Dec 20)"
        /// </summary>
        [HttpPost]
        [Route("upload")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(50 * 1024 * 1024)]
        public async Task<JsonResponse<ArReportUploadOutput>> Upload(
            List<IFormFile> files,
            string week,
            int? import_year,
            int? import_week,
            CancellationToken cancellationToken)
        {
            if (files == null || files.Count == 0)
            {
                throw new AppException("No files uploaded.");
            }

            // 最多4个文件
            if (files.Count > ArReportApplication.MaxFiles)
            {
                throw new AppException(
                    $"Maximum {ArReportApplication.MaxFiles} files allowed, " +
                    $"but received {files.Count}.");
            }

            var fileInputs = new List<ArReportFileInput>();

            foreach (var file in files)
            {
                if (file.Length == 0)
                    continue;

                await using var memoryStream = new MemoryStream();
                await file.CopyToAsync(memoryStream, cancellationToken);

                fileInputs.Add(new ArReportFileInput
                {
                    file_name = file.FileName,
                    file_content = memoryStream.ToArray()
                });
            }

            if (fileInputs.Count == 0)
            {
                throw new AppException("All uploaded files are empty.");
            }

            var result = await _arReportApplication.UploadAndRecognize(
                fileInputs, week, import_year, import_week);

            return new JsonResponse<ArReportUploadOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 分页查询AR报表上传历史记录
        /// 支持按 import_year、import_week、import_status、import_batch_no 筛选
        /// </summary>
        [HttpGet]
        [Route("import-log")]
        public async Task<JsonResponse<ArImportLogQueryOutput>> QueryImportLog(
            [FromQuery] ArImportLogQueryInput input)
        {
            var result = await _arReportApplication.QueryImportLog(input);
            return new JsonResponse<ArImportLogQueryOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 分页查询 AR_PROFILE（AR账户扩展配置）数据
        /// </summary>
        [HttpGet]
        [Route("ar-profile")]
        public async Task<JsonResponse<ArProfileQueryOutput>> QueryArProfile(
            [FromQuery] ArProfileQueryInput input)
        {
            var result = await _arReportApplication.QueryArProfile(input);
            return new JsonResponse<ArProfileQueryOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 分页查询 SOA_RECORD（对账单记录）数据
        /// </summary>
        [HttpGet]
        [Route("soa-record")]
        public async Task<JsonResponse<SoaRecordQueryOutput>> QuerySoaRecord(
            [FromQuery] SoaRecordQueryInput input)
        {
            var result = await _arReportApplication.QuerySoaRecord(input);
            return new JsonResponse<SoaRecordQueryOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 分页查询 AR_AGING_SUMMARY（AR账龄汇总）数据
        /// </summary>
        [HttpGet]
        [Route("ar-aging-summary")]
        public async Task<JsonResponse<ArAgingSummaryQueryOutput>> QueryArAgingSummary(
            [FromQuery] ArAgingSummaryQueryInput input)
        {
            var result = await _arReportApplication.QueryArAgingSummary(input);
            return new JsonResponse<ArAgingSummaryQueryOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 分页查询 NET_AR_AP_MATCHING（AR/AP净额匹配）数据
        /// </summary>
        [HttpGet]
        [Route("net-ar-ap-matching")]
        public async Task<JsonResponse<NetArApMatchingQueryOutput>> QueryNetArApMatching(
            [FromQuery] NetArApMatchingQueryInput input)
        {
            var result = await _arReportApplication.QueryNetArApMatching(input);
            return new JsonResponse<NetArApMatchingQueryOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 首页统计面板：meta + summary + agentRanking + agingByCurrency
        /// 支持 period(YYYY-MM)、currencies(多选)、branch、aging_method、group_by 筛选参数
        /// </summary>
        [HttpGet]
        [Route("statistics")]
        public async Task<JsonResponse<ArReportStatisticsOutput>> GetStatistics(
            [FromQuery] ArReportStatisticsInput input)
        {
            var result = await _arReportApplication.GetStatistics(input);
            return new JsonResponse<ArReportStatisticsOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// Net AR&amp;AP 匹配统计：按币种、匹配状态、AR账户分组统计
        /// 可选按 import_year/import_week 筛选
        /// </summary>
        [HttpGet]
        [Route("net-ar-ap-matching/statistics")]
        public async Task<JsonResponse<NetArApMatchingStatisticsOutput>> GetNetArApMatchingStatistics(
            [FromQuery] NetArApMatchingStatisticsInput input)
        {
            var result = await _arReportApplication.GetNetArApMatchingStatistics(input);
            return new JsonResponse<NetArApMatchingStatisticsOutput>
            {
                Data = result
            };
        }

        /// <summary>
        /// 导出上传历史记录为Excel
        /// </summary>
        [HttpGet]
        [Route("import-log/export")]
        public async Task<IActionResult> ExportImportLog([FromQuery] ArImportLogQueryInput input)
        {
            var bytes = await _arReportApplication.ExportImportLog(input);
            var fileName = $"ar-import-log-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        /// <summary>
        /// 导出 AR_PROFILE 数据为Excel
        /// </summary>
        [HttpGet]
        [Route("ar-profile/export")]
        public async Task<IActionResult> ExportArProfile([FromQuery] ArProfileQueryInput input)
        {
            var bytes = await _arReportApplication.ExportArProfile(input);
            var fileName = $"ar-profile-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        /// <summary>
        /// 导出 SOA_RECORD 数据为Excel
        /// </summary>
        [HttpGet]
        [Route("soa-record/export")]
        public async Task<IActionResult> ExportSoaRecord([FromQuery] SoaRecordQueryInput input)
        {
            var bytes = await _arReportApplication.ExportSoaRecord(input);
            var fileName = $"soa-record-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        /// <summary>
        /// 导出 AR_AGING_SUMMARY 数据为Excel
        /// </summary>
        [HttpGet]
        [Route("ar-aging-summary/export")]
        public async Task<IActionResult> ExportArAgingSummary([FromQuery] ArAgingSummaryQueryInput input)
        {
            var bytes = await _arReportApplication.ExportArAgingSummary(input);
            var fileName = $"ar-aging-summary-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }

        /// <summary>
        /// 导出 NET_AR_AP_MATCHING 数据为Excel
        /// </summary>
        [HttpGet]
        [Route("net-ar-ap-matching/export")]
        public async Task<IActionResult> ExportNetArApMatching([FromQuery] NetArApMatchingQueryInput input)
        {
            var bytes = await _arReportApplication.ExportNetArApMatching(input);
            var fileName = $"net-ar-ap-matching-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}