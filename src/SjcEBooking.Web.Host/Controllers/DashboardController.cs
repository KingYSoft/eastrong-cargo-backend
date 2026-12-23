using Facade.Core.Web;
using Microsoft.AspNetCore.Mvc;
using SjcEBooking.Application.Dashboard;
using SjcEBooking.Application.Dashboard.Dto;
using SjcEBooking.Web.Core.Controllers;
using System;
using System.Threading.Tasks;

namespace SjcEBooking.Web.Host.Controllers
{
    [Route("dashboard")]
    public class DashboardController : SjcEBookingControllerBase
    {
        private readonly IDashboardApplication _dashboardApplication;

        public DashboardController(IDashboardApplication dashboardApplication)
        {
            _dashboardApplication = dashboardApplication;
        }

        [HttpGet]
        [Route("booking-analysis")]
        public async Task<JsonResponse<DashboardBookingAnalysisOutput>> BookingAnalysis(
            [FromQuery] string period = "lastMonth",
            [FromQuery] int months = 12)
        {
            return new JsonResponse<DashboardBookingAnalysisOutput>
            {
                Data = await _dashboardApplication.GetBookingAnalysis(period, months),
            };
        }

        /// <summary>
        /// 查询当前组织最近创建的 Booking，默认返回 10 条。
        /// </summary>
        [HttpGet]
        [Route("latest-bookings")]
        public async Task<JsonResponse<DashboardLatestBookingsOutput>> LatestBookings(
            [FromQuery] int maxResultCount = 10)
        {
            return new JsonResponse<DashboardLatestBookingsOutput>
            {
                Data = await _dashboardApplication.GetLatestBookings(maxResultCount),
            };
        }

        /// <summary>
        /// 查询最近月份的 Booking、TEU 和 CBM 统计，默认返回 12 个月。
        /// </summary>
        [HttpGet]
        [Route("monthly-volume")]
        public async Task<JsonResponse<DashboardMonthlyVolumeOutput>> MonthlyVolume(
            [FromQuery] int months = 12)
        {
            return new JsonResponse<DashboardMonthlyVolumeOutput>
            {
                Data = await _dashboardApplication.GetMonthlyVolume(months),
            };
        }

        /// <summary>
        /// 导出当前组织最近创建的 Booking，默认导出 10 条。
        /// </summary>
        [HttpGet]
        [Route("latest-bookings/export")]
        public async Task<IActionResult> ExportLatestBookings([FromQuery] int maxResultCount = 10)
        {
            var bytes = await _dashboardApplication.ExportLatestBookings(maxResultCount);
            var fileName = $"dashboard-latest-bookings-{DateTime.Now:yyyyMMddHHmmss}.xlsx";
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
        }
    }
}
