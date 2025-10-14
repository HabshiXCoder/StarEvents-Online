using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Starevents.Models
{
    // This model is for admin analytics dashboard and report views.
    public class Report
    {
        public int Id { get; set; }

        // Report name/title
        public string? Name { get; set; }

        // Type of report (e.g. "Sales", "Attendance", etc.)
        public string? Type { get; set; }

        // Organizer info
        public string? OrganizerId { get; set; }
        public virtual ApplicationUser? Organizer { get; set; }

        // Event info
        public int? EventId { get; set; }
        public virtual Event? Event { get; set; }

        // Report period
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // When the report was generated
        public DateTime GeneratedAt { get; set; }

        // Status: Completed, Pending, Failed, etc.
        public string? Status { get; set; }

        // Path to generated file (for download)
        public string? FilePath { get; set; }

        // Example analytics fields (customize as needed)
        public int TotalEvents { get; set; }
        public int TotalTicketsSold { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalRevenue { get; set; }

        public int TotalVenues { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalOrganizers { get; set; }

        // Optionally: add fields for most popular event, etc.
        public string? TopEventName { get; set; }
        public int TopEventTicketsSold { get; set; }

        // Add more fields if you need more analytics!
    }
}