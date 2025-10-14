using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Starevents.Models;

namespace Starevents.Controllers
{
    // d. INHERITANCE: All role controllers can inherit shared logic
    // b. ENCAPSULATION: Private/protected members
    public class BaseController : Controller
    {
        protected readonly UserManager<ApplicationUser> _userManager;
        protected readonly SignInManager<ApplicationUser> _signInManager;

        // f. LOOSE COUPLING: DI for services
        public BaseController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // c. ABSTRACTION: Expose only necessary logic
        protected bool IsInRole(string role) => User.IsInRole(role);
        protected void SetFlash(string message) => TempData["Flash"] = message;
    }
}