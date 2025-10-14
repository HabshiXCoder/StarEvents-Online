using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Starevents.ViewModels
{
    public class OrganizerRegisterViewModel
    {
        [Required]
        public string? FullName { get; set; }
        [Required]
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Organization { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
        public IFormFile? ProfilePicture { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Gender { get; set; }

        // Make these fields OPTIONAL by removing [Required]
        public string? Website { get; set; }
        public string? Bio { get; set; }
        public string? LinkedIn { get; set; }
        public string? Twitter { get; set; }
        public string? Facebook { get; set; }
        public string? RegistrationNotes { get; set; }
    }
}