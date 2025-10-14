using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Starevents.Models;

namespace Starevents.ViewModels
{
    public class ManageVenueViewModel
    {
        // For create venue form
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Location { get; set; }
        [Required]
        public string? City { get; set; }
        [Required]
        public string? Country { get; set; }
        public int Capacity { get; set; }
        public string? Address { get; set; }
        public string? ContactInfo { get; set; }
        public string? Description { get; set; }

        // For table
        public List<Venue> Venues { get; set; } = new();
    }
}