using System;

namespace Starevents.ViewModels
{
    public class CustomerEventDetailsViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime EventDate { get; set; }
        public decimal Price { get; set; }
        public string VenueName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string OrganizerName { get; set; } = "";
        public int Capacity { get; set; }
        public int RemainingCapacity { get; set; }
        public bool FewSeatsLeft { get; set; }
        public bool IsNew { get; set; }
        public string Status { get; set; } = "";
        public string VenueLocation { get; set; } = "";
        public string VenueAddress { get; set; } = "";
        public string EventBannerUrl { get; set; } = "/img/event-default.jpg";
        // Add more details as needed.
    }
}