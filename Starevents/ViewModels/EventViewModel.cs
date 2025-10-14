using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Starevents.ViewModels
{
    public class EventViewModel
    {
        // Basic Event Info
        public int Id { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Event Title")]
        public string? Title { get; set; }

        [Display(Name = "Description")]
        [StringLength(800)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Event Date & Time")]
        [DataType(DataType.DateTime)]
        public DateTime EventDate { get; set; }

        [Required]
        [Display(Name = "Price per Ticket")]
        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        [Required]
        [Display(Name = "Capacity")]
        public int Capacity { get; set; }

        [Display(Name = "Status")]
        public string? Status { get; set; } // Active/Inactive/Cancelled

        // Venue Info
        [Required]
        [Display(Name = "Venue")]
        public int VenueId { get; set; }

        public string? VenueName { get; set; }
        public List<VenueDropdownViewModel> Venues { get; set; } = new();

        // Organizer Info
        [Required]
        [Display(Name = "Organizer")]
        public string? OrganizerId { get; set; }
        public string? OrganizerName { get; set; }
        public List<OrganizerDropdownViewModel> Organizers { get; set; } = new();

        // Category Info
        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public List<CategoryDropdownViewModel> Categories { get; set; } = new();

        // CRUD/Operations
        public bool IsEdit { get; set; }

        // Related collections for details view/edit
        public List<TicketSummaryViewModel> Tickets { get; set; } = new();
        public List<PromoCodeSummaryViewModel> PromoCodes { get; set; } = new();

        // Methods for event operations (can be implemented in service/controller)
        public void AddEvent(EventViewModel newEvent) { /*...*/ }
        public void EditEvent(EventViewModel updatedEvent) { /*...*/ }
        public void DeleteEvent(int eventId) { /*...*/ }
        public void AddVenue(int venueId) { /*...*/ }
        public void SetEventDate(DateTime date) { EventDate = date; }
        public void AddPromoCode(PromoCodeSummaryViewModel promoCode) { PromoCodes.Add(promoCode); }
        public void AddTicket(TicketSummaryViewModel ticket) { Tickets.Add(ticket); }
    }

    // Dropdown helpers
    public class VenueDropdownViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
    public class OrganizerDropdownViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }
    public class CategoryDropdownViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
    }

    // Related summaries
    public class TicketSummaryViewModel
    {
        public int TicketId { get; set; }
        public string? CustomerName { get; set; }
        public string? PaymentStatus { get; set; }
        public DateTime PurchasedAt { get; set; }
    }
    public class PromoCodeSummaryViewModel
    {
        public int PromoId { get; set; }
        public string? Code { get; set; }
        public decimal Discount { get; set; }
        public DateTime Expiry { get; set; }
    }
}