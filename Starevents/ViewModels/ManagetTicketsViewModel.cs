using System;
using System.Collections.Generic;

namespace Starevents.ViewModels
{
    public class ManageTicketsViewModel
    {
        public List<TicketItem> Tickets { get; set; } = new();
        public List<EventItem> Events { get; set; } = new();
        public int? SelectedEventId { get; set; }
        public string? SearchCustomer { get; set; } = "";

        public class TicketItem
        {
            public int Id { get; set; }
            public string? EventTitle { get; set; }
            public string? CustomerName { get; set; }
            public string? CustomerEmail { get; set; }
            public DateTime BookingDate { get; set; }
            public string? Status { get; set; }
            public string? QRCodePath { get; set; }
            public decimal? Price { get; set; }
            public string? PromoCode { get; set; }
        }

        public class EventItem
        {
            public int Id { get; set; }
            public string? Title { get; set; }
            public int Capacity { get; set; }
            public int BookedTickets { get; set; }
        }
    }
}