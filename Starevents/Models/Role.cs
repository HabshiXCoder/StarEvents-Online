using Microsoft.AspNetCore.Identity;

namespace Starevents.Models
{
    public class Role : IdentityRole
    {
        public string? Description { get; set; }
    }
}