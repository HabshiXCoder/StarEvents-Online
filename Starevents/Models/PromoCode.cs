using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Starevents.Models
{
    public class PromoCode
    {
        public int Id { get; set; }

        [Required]
        public string? Code { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        public int DiscountPercent { get; set; }

        public DateTime Expiry { get; set; }

        public string? OrganizerId { get; set; }
        public int? EventId { get; set; }
        public int MaxUsage { get; set; }
        public int CurrentUsage { get; set; }
        public bool IsActive { get; set; } = true;

        // Add this property to fix CS1061 errors!
        public string? Description { get; set; }

        // Navigation properties
        public virtual ApplicationUser? Organizer { get; set; }
        public virtual Event? Event { get; set; }
    }
}