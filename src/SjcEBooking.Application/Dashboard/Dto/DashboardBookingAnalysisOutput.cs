using System.Collections.Generic;
using SjcEBooking.Application.Po.Dto;

namespace SjcEBooking.Application.Dashboard.Dto
{
    public class DashboardBookingAnalysisOutput
    {
        public int total_count { get; set; }
        public int draft_count { get; set; }
        public int submit_count { get; set; }
        public int release_count { get; set; }
        public int si_submit_count { get; set; }
        public int cancelled_count { get; set; }
        public int daily_count { get; set; }
        public int weekly_count { get; set; }
        public int monthly_count { get; set; }
        public List<DashboardConsigneeAnalysisOutput> booking_analysis { get; set; } = new();


        /// <summary>
        /// 统计结束年份。
        /// </summary>
        public int year { get; set; }

        /// <summary>
        /// 统计月份数量。
        /// </summary>
        public int months { get; set; }

        /// <summary>
        /// 月度 Booking/TEU/CBM 明细。
        /// </summary>
        public List<DashboardMonthlyVolumeItemOutput> monthly_items { get; set; } = new();

        /// <summary>
        /// TEU 最高的月份，使用 yyyy-MM 格式。
        /// </summary>
        public string peak_month { get; set; }

        /// <summary>
        /// 单月最高 TEU。
        /// </summary>
        public decimal peak_teu { get; set; }

        /// <summary>
        /// 统计月份的平均 TEU。
        /// </summary>
        public decimal average_monthly_teu { get; set; }

        /// <summary>
        /// 统计月份的 Booking 总数。
        /// </summary>
        public int total_booking_count { get; set; }

        /// <summary>
        /// 统计月份的 CBM 总量。
        /// </summary>
        public decimal total_volume_cbm { get; set; }

        /// <summary>
        /// 当前年份年初至今的 TEU 总量。
        /// </summary>
        public decimal total_ytd_teu { get; set; }

        /// <summary>
        /// 当前年份年初至今的 CBM 总量。
        /// </summary>
        public decimal total_ytd_volume_cbm { get; set; }
    }

    public class DashboardConsigneeAnalysisOutput
    {
        public string consignee_name { get; set; }
        public int count { get; set; }
    }
}
