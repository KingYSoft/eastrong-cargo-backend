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
        public List<EbookingBkgBookingDtoOutput> latest_bookings { get; set; } = new();
    }

    public class DashboardConsigneeAnalysisOutput
    {
        public string consignee_name { get; set; }
        public int count { get; set; }
    }
}
