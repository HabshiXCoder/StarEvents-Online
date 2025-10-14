using System;
using System.Collections.Generic;

namespace Starevents.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalEvents { get; set; }
        public int TotalTickets { get; set; }
        public decimal TotalRevenue { get; set; }

        public int TotalOrganizers { get; set; }
        public int ActiveOrganizers { get; set; }
        public int InactiveOrganizers { get; set; }
        public List<OrganizerSummary> RecentOrganizers { get; set; } = new List<OrganizerSummary>();

        public List<UserSummary> RecentUsers { get; set; } = new List<UserSummary>();
        public List<EventSummary> UpcomingEvents { get; set; } = new List<EventSummary>();

        // Add this property for Organizer registration modal binding!
        public OrganizerRegisterViewModel OrganizerRegister { get; set; } = new OrganizerRegisterViewModel();
    }

    public class UserSummary
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Role { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class EventSummary
    {
        public string? Title { get; set; }
        public string? OrganizerName { get; set; }
        public DateTime EventDate { get; set; }
        public string? VenueName { get; set; }
    }

    public class OrganizerSummary
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Organization { get; set; }
        public bool IsActive { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}