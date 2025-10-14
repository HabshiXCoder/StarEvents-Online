using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Starevents.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [MaxLength(80, ErrorMessage = "Category name cannot exceed 80 characters.")]
        public string? Name { get; set; }

        [MaxLength(250, ErrorMessage = "Description cannot exceed 250 characters.")]
        public string? Description { get; set; }

        // Navigation property: events belonging to this category
        public virtual ICollection<Event> Events { get; set; } = new List<Event>();
    }
}