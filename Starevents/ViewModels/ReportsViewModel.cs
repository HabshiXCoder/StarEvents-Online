using System.Collections.Generic;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class ReportsViewModel
    {
        public List<Report> Reports { get; set; } = new();
        public int TotalEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalVenues { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrganizers { get; set; }

        // Top event info for summary/chart/table
        public string? TopEventName { get; set; }
        public int TopEventTicketsSold { get; set; }

        // Add organizer filtering support if needed
        public string? SelectedOrganizerId { get; set; }
        public string? SelectedReportType { get; set; }
        public string? SelectedOrganizerName { get; set; }

        // Add start/end date for filtering and display
        public System.DateTime? SelectedStartDate { get; set; }
        public System.DateTime? SelectedEndDate { get; set; }

        // Add extra summary fields if needed
        public int? TotalPromoCodesUsed { get; set; }
        public decimal? TotalRefunds { get; set; }
    }
}