using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class AddPromoCodeViewModel
    {
        // For new promo code form
        [Required]
        public string? Code { get; set; }
        public int DiscountPercent { get; set; }
        public decimal Discount { get; set; }
        [Required]
        public DateTime Expiry { get; set; }
        public int? EventId { get; set; }
        [Required]
        public int MaxUsage { get; set; }

        // For dropdowns
        public List<Event> Events { get; set; } = new();

        // For list
        public List<PromoCode> PromoCodes { get; set; } = new();
    }
}