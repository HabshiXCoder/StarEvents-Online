using System;
using System.Collections.Generic;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class OrganizerReportsViewModel
    {
        public int TotalEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPromoUsed { get; set; }
        public int TotalVenues { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrganizers { get; set; }
        public string? Type { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<EventReportItem> EventReports { get; set; } = new();
        public List<PromoReportItem> PromoReports { get; set; } = new();
        public List<Report> RecentReports { get; set; } = new();
    }

    public class EventReportItem
    {
        public string? EventTitle { get; set; }
        public DateTime EventDate { get; set; }
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public int PromoUsed { get; set; }
        public string? Status { get; set; }
    }

    public class PromoReportItem
    {
        public string? Code { get; set; }
        public string? EventTitle { get; set; }
        public int CurrentUsage { get; set; }
        public int MaxUsage { get; set; }
        public int DiscountPercent { get; set; }
        public decimal FlatDiscount { get; set; }
        public bool IsActive { get; set; }
    }
}