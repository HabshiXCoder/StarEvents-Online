using System;
using System.ComponentModel.DataAnnotations;

namespace Starevents.Models
{
    // Encapsulation: Only exposes needed properties for contact
    public class ContactMessage
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string? Name { get; set; }

        [Required, MaxLength(80), EmailAddress]
        public string? Email { get; set; }

        [Required, MaxLength(100)]
        public string? Subject { get; set; }

        [Required, MaxLength(600)]
        public string? Message { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    }
}