using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class CreateEventViewModel
    {
        // ADD THIS FOR EDITING
        public int Id { get; set; }

        [Required]
        public string? Title { get; set; }
        [Required]
        public DateTime EventDate { get; set; }
        [Required]
        public int VenueId { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        [Range(0.0, double.MaxValue)]
        public decimal Price { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
        public string? Description { get; set; }
        public string? Organization { get; set; }

        // For dropdowns
        public List<Venue> Venues { get; set; } = new();
        public List<Category> Categories { get; set; } = new();
    }
}