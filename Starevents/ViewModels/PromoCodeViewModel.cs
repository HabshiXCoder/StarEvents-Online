using System;

namespace Starevents.ViewModels
{
    public class PromoCodeViewModel
    {
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal DiscountAmount { get; set; }
    }
}