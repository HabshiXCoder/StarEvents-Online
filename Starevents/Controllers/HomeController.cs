using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Starevents.Data;
using Starevents.Models;
using Starevents.ViewModels;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Starevents.Controllers
{
    public class HomeController : Controller
    {
        private readonly StareventsDbContext _db;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(StareventsDbContext db, UserManager<ApplicationUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var vm = new IndexViewModel();

            // Shared Data: Featured and Recent Events
            vm.FeaturedEvents = await _db.Events
                .Include(e => e.Venue)
                .Include(e => e.Organizer)
                .Where(e => e.Status == "Active" && e.EventDate >= DateTime.Today)
                .OrderBy(e => e.EventDate)
                .Take(3).ToListAsync();

            vm.RecentEvents = await _db.Events
                .Include(e => e.Venue)
                .Include(e => e.Organizer)
                .OrderByDescending(e => e.CreatedAt)
                .Take(5).ToListAsync();

            vm.TotalEvents = await _db.Events.CountAsync();
            vm.TotalUsers = await _db.Users.CountAsync();
            vm.TotalVenues = await _db.Venues.CountAsync();
            vm.TotalCategories = await _db.Categories.CountAsync();

            vm.Organizers = await _db.Users
                .Where(u => u.Role == "Organizer")
                .OrderByDescending(u => u.CreatedAt)
                .Take(5).ToListAsync();

            // Role-specific Data
            if (User.Identity?.IsAuthenticated ?? false)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);

                    vm.CurrentUser = user;

                    if (roles.Contains("Customer"))
                    {
                        vm.UpcomingEvents = await _db.Events
                            .Where(e => e.EventDate >= DateTime.Today && e.Status == "Active")
                            .OrderBy(e => e.EventDate)
                            .Take(5).ToListAsync();

                        vm.MyTickets = await _db.Tickets
                            .Include(t => t.Event)
                            .Where(t => t.UserId == user.Id && t.Event.EventDate >= DateTime.Today)
                            .OrderBy(t => t.Event.EventDate)
                            .ToListAsync();
                    }
                    else if (roles.Contains("Organizer"))
                    {
                        vm.MyOrganizedEvents = await _db.Events
                            .Where(e => e.OrganizerId == user.Id)
                            .OrderByDescending(e => e.CreatedAt)
                            .Take(5).ToListAsync();

                        vm.MyEventsCount = await _db.Events.CountAsync(e => e.OrganizerId == user.Id);
                        vm.MyUpcomingEventsCount = await _db.Events.CountAsync(e => e.OrganizerId == user.Id && e.EventDate >= DateTime.Today);
                    }
                    else if (roles.Contains("Admin"))
                    {
                        vm.LatestEvents = await _db.Events
                            .Include(e => e.Organizer)
                            .OrderByDescending(e => e.CreatedAt)
                            .Take(10).ToListAsync();

                        vm.LatestUsers = await _db.Users
                            .OrderByDescending(u => u.CreatedAt)
                            .Take(10).ToListAsync();
                    }
                }
                // If user is null, treat as guest (no role-specific data)
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                _db.ContactMessages.Add(model);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Thank you for contacting us! We will get back to you soon.";
                return RedirectToAction("Contact");
            }
            TempData["Error"] = "Please correct your details and try again.";
            return View(model);
        }
    }
}