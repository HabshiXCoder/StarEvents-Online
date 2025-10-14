using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Starevents.Models
{
    public class Event
    {
        public int Id { get; set; }
        [Required]
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime EventDate { get; set; }
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public string? Status { get; set; }

        // Foreign Keys
        public int VenueId { get; set; }
        public string? OrganizerId { get; set; }
        public int CategoryId { get; set; }

        // Navigation
        public virtual Venue? Venue { get; set; }
        public virtual ApplicationUser? Organizer { get; set; }
        public virtual Category? Category { get; set; }

        public DateTime CreatedAt { get; set; }
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

        [NotMapped]
        public int RemainingCapacity
        {
            get
            {
                // Only count tickets that are booked (not cancelled etc.)
                return Capacity - (Tickets?.Count(t => t.Status == "Booked") ?? 0);
            }
        }
    }
}