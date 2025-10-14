using System;

namespace Starevents.ViewModels
{
    public class MyTicketViewModel
    {
        public int TicketId { get; set; }
        public string EventTitle { get; set; } = "";
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = "";
        public decimal Price { get; set; }
        public string Status { get; set; } = "";
        public string QRCodePath { get; set; } = "";
        public string PromoCode { get; set; } = "";
        public string PaymentStatus { get; set; } = "";
        public decimal? RefundAmount { get; set; }
        public DateTime? RefundDate { get; set; }
        public string TransactionId { get; set; } = "";
    }
}