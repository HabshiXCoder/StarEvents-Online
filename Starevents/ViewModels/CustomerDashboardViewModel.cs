using System;
using System.Collections.Generic;

namespace Starevents.ViewModels
{
    public class CustomerDashboardViewModel
    {
        public string CustomerName { get; set; } = "";
        public int TotalTickets { get; set; }
        public decimal TotalSpent { get; set; }
        public int DistinctEventsAttended { get; set; }
        public DateTime? LastTicketBookedDate { get; set; }
        public List<CustomerTicketItem> UpcomingTickets { get; set; } = new();
        public List<CustomerTicketItem> PastTickets { get; set; } = new();
    }

    public class CustomerTicketItem
    {
        public int Id { get; set; }
        public string EventTitle { get; set; } = "";
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public decimal Price { get; set; }
        public string Status { get; set; } = "";
        public string? QRCodePath { get; set; }
        public string PromoCode { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
        public DateTime BookingDate { get; set; }
        public string OrganizerName { get; set; } = "";
    }
}