using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Starevents.Models
{
    public class Venue
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        [Required]
        public string? Location { get; set; }

        // ADDED PROPERTIES for your Razor and controller logic
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public bool IsActive { get; set; } = true;

        public int Capacity { get; set; }
        public string? ContactInfo { get; set; }
        public string? Description { get; set; }

        // Navigation
        public virtual ICollection<Event>? Events { get; set; }
    }
}