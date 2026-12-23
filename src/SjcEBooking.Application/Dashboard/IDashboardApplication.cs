using SjcEBooking.Application.Dashboard.Dto;
using System.Threading.Tasks;

namespace SjcEBooking.Application.Dashboard
{
    public interface IDashboardApplication : ISjcEBookingApplicationBase
    {
        Task<DashboardBookingAnalysisOutput> GetBookingAnalysis(string period, int months = 12);

        /// <summary>
        /// 查询当前组织最近创建的 Booking。
        /// </summary>
        Task<DashboardLatestBookingsOutput> GetLatestBookings(int maxResultCount = 10);

        /// <summary>
        /// 查询当前组织的月度 Booking/TEU/CBM 统计。
        /// </summary>
        Task<DashboardMonthlyVolumeOutput> GetMonthlyVolume(int months = 12);

        /// <summary>
        /// 导出当前组织最近创建的 Booking。
        /// </summary>
        Task<byte[]> ExportLatestBookings(int maxResultCount = 10);
    }
}
