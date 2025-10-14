using System;
using System.Collections.Generic;

namespace Starevents.ViewModels
{
    public class CheckoutViewModel
    {
        public int TicketId { get; set; }
        public int EventId { get; set; }
        public string EventTitle { get; set; } = "";
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = "";
        public decimal Price { get; set; }
        public string CustomerName { get; set; } = "";
        public string CustomerEmail { get; set; } = "";
        public string PromoCode { get; set; } = "";
        public decimal DiscountAmount { get; set; }
        public decimal FinalAmount => Price - DiscountAmount;
        public string Status { get; set; } = "";
        public string TransactionId { get; set; } = "";
        public string QRCodePath { get; set; } = "";
        public string StripePublishableKey { get; set; } = "";

        public List<PromoCodeViewModel> BestPromoCodes { get; set; } = new List<PromoCodeViewModel>();
        public List<PromoCodeViewModel> AllPromoCodes { get; set; } = new List<PromoCodeViewModel>();
    }
}