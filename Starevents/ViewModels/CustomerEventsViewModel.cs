using System;
using System.Collections.Generic;

namespace Starevents.ViewModels
{
    public class CustomerEventsViewModel
    {
        public List<CustomerEventItem> Events { get; set; } = new();
        public List<EventCategoryItem> Categories { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
        public string SearchQuery { get; set; } = "";
        public DateTime? SelectedDate { get; set; }
        public decimal? MaxPrice { get; set; }
        public bool OnlyAvailable { get; set; }
    }

    public class CustomerEventItem
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; } = "";
        public DateTime EventDate { get; set; }
        public decimal Price { get; set; }
        public string VenueName { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public string OrganizerName { get; set; } = "";
        public string OrganizerAvatarUrl { get; set; } = "";
        public string BannerUrl { get; set; } = "/img/event-default.jpg";
        public int Capacity { get; set; }
        public int RemainingCapacity { get; set; }
        public bool FewSeatsLeft { get; set; }
        public bool IsNew { get; set; }
        public bool CanBook { get; set; }
    }

    public class EventCategoryItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
    }
}