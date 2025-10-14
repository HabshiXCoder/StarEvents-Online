using System;

namespace Starevents.ViewModels
{
    public class CancelTicketViewModel
    {
        public int TicketId { get; set; }
        public string EventTitle { get; set; } = "";
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = "";
        public decimal Price { get; set; }
        public string Status { get; set; } = "";
        public string PromoCode { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
        public decimal RefundAmount { get; set; }
    }

    public class CancelTicketResultViewModel
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
    }
}