using System;
using System.Collections.Generic;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class IndexViewModel
    {
        // Shared
        public List<Event> FeaturedEvents { get; set; } = new();
        public List<Event> RecentEvents { get; set; } = new();
        public List<ApplicationUser> Organizers { get; set; } = new();
        public int TotalEvents { get; set; }
        public int TotalUsers { get; set; }
        public int TotalVenues { get; set; }
        public int TotalCategories { get; set; }

        // Customer data
        public ApplicationUser? CurrentUser { get; set; }
        public List<Event> UpcomingEvents { get; set; } = new();
        public List<Ticket> MyTickets { get; set; } = new();

        // Organizer data
        public List<Event> MyOrganizedEvents { get; set; } = new();
        public int MyEventsCount { get; set; }
        public int MyUpcomingEventsCount { get; set; }

        // Admin data
        public List<Event> LatestEvents { get; set; } = new();
        public List<ApplicationUser> LatestUsers { get; set; } = new();
    }
}