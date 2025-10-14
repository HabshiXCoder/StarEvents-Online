using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;

namespace Starevents.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public string? ProfileImage { get; set; }
        public DateTime? DateOfBirth { get; set; } // Use nullable for optional
        public DateTime CreatedAt { get; set; }

        // Custom properties for Admin/Organizer features
        public string? Role { get; set; }
        public string? Organization { get; set; }
        public bool IsActive { get; set; } = true;
        public string? City { get; set; }
        public string? Country { get; set; }

        // Navigation properties
        public virtual ICollection<Event>? OrganizedEvents { get; set; }
        public virtual ICollection<Ticket>? Tickets { get; set; }
        public virtual ICollection<PromoCode>? PromoCodes { get; set; }
    }
}