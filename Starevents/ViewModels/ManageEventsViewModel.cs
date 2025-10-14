using System.Collections.Generic;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class ManageEventsViewModel
    {
        public List<Event> Events { get; set; } = new();
        public List<Venue> Venues { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}