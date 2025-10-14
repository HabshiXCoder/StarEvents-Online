using System;

namespace Starevents.ViewModels
{
    public class PaymentViewModel
    {
        // Payment Info
        public int Id { get; set; }
        public string? PaymentId { get; set; } // Stripe PaymentId or custom ID
        public decimal Amount { get; set; }
        public string? Status { get; set; }
        public DateTime Date { get; set; }
        public string? PaymentMethod { get; set; }

        // Ticket Info
        public int TicketId { get; set; }
        public string? TicketStatus { get; set; }
        public DateTime? BookingDate { get; set; }

        // User Info
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }

        // Event Info
        public int? EventId { get; set; }
        public string? EventTitle { get; set; }
        public DateTime? EventDate { get; set; }
        public string? EventStatus { get; set; }

        // Organizer Info
        public string? OrganizerId { get; set; }
        public string? OrganizerName { get; set; }

        // Venue Info
        public int? VenueId { get; set; }
        public string? VenueName { get; set; }
        public string? VenueLocation { get; set; }
    }
}