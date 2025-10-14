using System.Collections.Generic;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class OrganizerDashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int UpcomingEvents { get; set; }
        public int PastEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; } // <-- NEW
        public List<Event> UpcomingEventList { get; set; } = new();
        public List<Event> PastEventList { get; set; } = new();
        public List<PromoCode> PromoCodeList { get; set; } = new();
    }
}