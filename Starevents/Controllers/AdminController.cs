using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Starevents.Data;
using Starevents.Models;
using Starevents.Services;
using Starevents.ViewModels;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Starevents.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly StareventsDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(StareventsDbContext context, IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        public IActionResult Dashboard()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalUsers = _context.Users.Count(),
                TotalEvents = _context.Events.Count(),
                TotalTickets = _context.Tickets.Count(),
                TotalRevenue = _context.Payments.Sum(p => (decimal?)p.Amount) ?? 0,
                TotalOrganizers = _context.Users.Count(u => u.Role == "Organizer"),
                ActiveOrganizers = _context.Users.Count(u => u.Role == "Organizer" && u.IsActive),
                InactiveOrganizers = _context.Users.Count(u => u.Role == "Organizer" && !u.IsActive),
                RecentOrganizers = _context.Users
                    .Where(u => u.Role == "Organizer")
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(6)
                    .Select(u => new OrganizerSummary
                    {
                        FullName = u.FullName ?? "",
                        Email = u.Email ?? "",
                        Organization = u.Organization ?? "",
                        IsActive = u.IsActive,
                        City = u.City ?? "",
                        Country = u.Country ?? "",
                        CreatedAt = u.CreatedAt
                    }).ToList(),
                RecentUsers = _context.Users
                    .OrderByDescending(u => u.CreatedAt)
                    .Take(6)
                    .Select(u => new UserSummary
                    {
                        FullName = u.FullName ?? "",
                        Email = u.Email ?? "",
                        Role = u.Role ?? "",
                        CreatedAt = u.CreatedAt
                    }).ToList(),
                UpcomingEvents = _context.Events
                    .Where(e => e.EventDate >= DateTime.Now)
                    .OrderBy(e => e.EventDate)
                    .Take(6)
                    .Include(e => e.Organizer)
                    .Include(e => e.Venue)
                    .AsEnumerable()
                    .Select(e => new EventSummary
                    {
                        Title = e.Title ?? "",
                        OrganizerName = e.Organizer?.FullName ?? "",
                        EventDate = e.EventDate,
                        VenueName = e.Venue?.Name ?? ""
                    }).ToList(),
                OrganizerRegister = new OrganizerRegisterViewModel()
            };
            return View(vm);
        }

        public IActionResult AllUsers()
        {
            var users = _context.Users.ToList();
            return View(users);
        }

        public IActionResult Events()
        {
            var events = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Organizer)
                .Include(e => e.Category)
                .ToList();
            return View(events);
        }

        public IActionResult Venues()
        {
            var venues = _context.Venues.ToList();
            return View(venues);
        }

        public IActionResult PromoCodes()
        {
            var promoCodes = _context.PromoCodes.Include(p => p.Organizer).ToList();
            return View(promoCodes);
        }

        public IActionResult Payments()
        {
            var payments = _context.Payments
                .Include(p => p.Ticket)
                .ThenInclude(t => t.Event!)
                .ToList();

            return View(payments);
        }

        public IActionResult DeleteReport(int id)
        {
            var report = _context.Reports.Find(id);
            if (report == null)
            {
                TempData["Error"] = "Report not found.";
                return RedirectToAction("Reports");
            }

            _context.Reports.Remove(report);
            _context.SaveChanges();
            TempData["Success"] = "Report deleted.";
            return RedirectToAction("Reports");
        }

        public IActionResult DownloadReport(int id)
        {
            var report = _context.Reports.Find(id);
            if (report == null || string.IsNullOrWhiteSpace(report.FilePath))
            {
                TempData["Error"] = "Report or file not found.";
                return RedirectToAction("Reports");
            }
            var filePath = report.FilePath;
            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var fileName = System.IO.Path.GetFileName(filePath);
            return File(fileBytes, "application/octet-stream", fileName);
        }

        // POST: Admin/GenerateReport
        [HttpPost]
        public IActionResult GenerateReport(string type, string organizerId, DateTime? startDate, DateTime? endDate)
        {
            var payments = _context.Payments
                .Include(p => p.Ticket)
                .ThenInclude(t => t.Event)
                .AsQueryable();

            if (!string.IsNullOrEmpty(organizerId))
                payments = payments.Where(p => p.Ticket != null && p.Ticket.Event != null && p.Ticket.Event.OrganizerId == organizerId);

            if (startDate.HasValue)
                payments = payments.Where(p => p.Date >= startDate.Value);

            if (endDate.HasValue)
                payments = payments.Where(p => p.Date <= endDate.Value);

            var totalRevenue = payments.Sum(p => (decimal?)p.Amount) ?? 0;
            var totalTicketsSold = payments.Count();
            var totalEvents = payments
                .Select(p => p.Ticket != null ? p.Ticket.EventId : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .Count();
            var totalVenues = payments
                .Select(p => p.Ticket != null && p.Ticket.Event != null ? p.Ticket.Event.VenueId : (int?)null)
                .Where(id => id.HasValue)
                .Select(id => id!.Value)
                .Distinct()
                .Count();
            var totalCustomers = payments
                .Select(p => p.Ticket != null ? p.Ticket.UserId : (string?)null)
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .Count();

            var paymentsList = payments
                .Where(p => p.Ticket != null && p.Ticket.Event != null && !string.IsNullOrEmpty(p.Ticket.Event.Title))
                .ToList();

            var topEventGroup = paymentsList
                .GroupBy(p => p.Ticket!.Event!.Title ?? "N/A")
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            var report = new Report
            {
                Type = type,
                Name = $"{type} Report",
                OrganizerId = organizerId,
                StartDate = startDate,
                EndDate = endDate,
                GeneratedAt = DateTime.Now,
                Status = "Completed",
                TotalEvents = totalEvents,
                TotalTicketsSold = totalTicketsSold,
                TotalRevenue = totalRevenue,
                TotalVenues = totalVenues,
                TotalCustomers = totalCustomers,
                TotalOrganizers = string.IsNullOrEmpty(organizerId) ? _context.Users.Count(u => u.Role == "Organizer") : 1,
                TopEventName = topEventGroup?.Key ?? "N/A",
                TopEventTicketsSold = topEventGroup?.Count() ?? 0
            };

            _context.Reports.Add(report);
            _context.SaveChanges();

            return RedirectToAction("DetailsReport", new { id = report.Id });
        }

        public IActionResult Reports(string type, string organizerId, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Reports.AsQueryable();

            if (!string.IsNullOrEmpty(type))
                query = query.Where(r => r.Type == type);

            if (!string.IsNullOrEmpty(organizerId))
                query = query.Where(r => r.OrganizerId == organizerId);

            if (startDate.HasValue)
                query = query.Where(r => r.StartDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(r => r.EndDate <= endDate.Value);

            var reports = query
                .OrderByDescending(r => r.GeneratedAt)
                .ToList();

            var summary = new
            {
                TotalEvents = reports.Sum(r => r.TotalEvents),
                TotalTicketsSold = reports.Sum(r => r.TotalTicketsSold),
                TotalRevenue = reports.Sum(r => r.TotalRevenue),
                TotalVenues = reports.Sum(r => r.TotalVenues),
                TotalCustomers = reports.Sum(r => r.TotalCustomers),
                TotalOrganizers = reports.Sum(r => r.TotalOrganizers),
                TopEventName = reports
                    .OrderByDescending(r => r.TopEventTicketsSold)
                    .FirstOrDefault()?.TopEventName ?? "N/A",
                TopEventTicketsSold = reports
                    .OrderByDescending(r => r.TopEventTicketsSold)
                    .FirstOrDefault()?.TopEventTicketsSold ?? 0
            };

            var vm = new ReportsViewModel
            {
                Reports = reports,
                TotalEvents = summary.TotalEvents,
                TotalTicketsSold = summary.TotalTicketsSold,
                TotalRevenue = summary.TotalRevenue,
                TotalVenues = summary.TotalVenues,
                TotalCustomers = summary.TotalCustomers,
                TotalOrganizers = summary.TotalOrganizers,
                TopEventName = summary.TopEventName,
                TopEventTicketsSold = summary.TopEventTicketsSold
            };
            return View(vm);
        }

        public IActionResult DetailsReport(int id)
        {
            var report = _context.Reports
                .Include(r => r.Organizer)
                .Include(r => r.Event)
                .FirstOrDefault(r => r.Id == id);

            if (report == null)
            {
                TempData["Error"] = "Report not found.";
                return RedirectToAction("Reports");
            }

            return View(report);
        }

        [HttpGet]
        public IActionResult RegisterOrganizer()
        {
            return View(new OrganizerRegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterOrganizer(OrganizerRegisterViewModel model)
        {
            if (model == null || !ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all fields correctly.";
                return View(model);
            }

            if (_context.Users.Any(u => u.Email == (model.Email ?? "")))
            {
                TempData["Error"] = "An organizer with this email already exists.";
                return View(model);
            }

            var organizer = new ApplicationUser
            {
                UserName = model.Email ?? "",
                Email = model.Email ?? "",
                FullName = model.FullName ?? "",
                Address = model.Address ?? "",
                PhoneNumber = model.PhoneNumber ?? "", // Use PhoneNumber field from ViewModel
                Organization = model.Organization ?? "",
                City = model.City ?? "",
                Country = model.Country ?? "",
                Role = "Organizer",
                CreatedAt = DateTime.Now,
                IsActive = model.IsActive,
                DateOfBirth = model.DateOfBirth,
                ProfileImage = null, // Handle image upload if needed
                EmailConfirmed = true // Optionally set email confirmed
            };

            var result = await _userManager.CreateAsync(organizer, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(organizer, "Organizer");
                TempData["Success"] = "Organizer registered successfully. Advise them to change their password after first login.";
                return RedirectToAction("Dashboard");
            }
            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        [HttpGet]
        public IActionResult CreateEvent()
        {
            ViewBag.Venues = _context.Venues?.ToList() ?? new List<Venue>();
            ViewBag.Categories = _context.Categories?.ToList() ?? new List<Category>();
            ViewBag.Organizers = _context.Users?
                .Where(u => u.Role == "Organizer")
                .ToList() ?? new List<ApplicationUser>();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(Event model)
        {
            void PopulateDropdowns()
            {
                ViewBag.Venues = _context.Venues?.ToList() ?? new List<Venue>();
                ViewBag.Categories = _context.Categories?.ToList() ?? new List<Category>();
                ViewBag.Organizers = _context.Users?
                    .Where(u => u.Role == "Organizer")
                    .ToList() ?? new List<ApplicationUser>();
            }

            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(model);
            }

            model.CreatedAt = DateTime.UtcNow;

            _context.Events.Add(model);
            await _context.SaveChangesAsync();

            var organizer = _context.Users.FirstOrDefault(u => u.Id == model.OrganizerId);
            if (organizer != null && !string.IsNullOrWhiteSpace(organizer.Email))
            {
                var subject = "A New Event Has Been Assigned To You";
                var body = $@"
            Dear {organizer.FullName ?? "Organizer"},<br/><br/>
            A new event <b>{model.Title ?? "Untitled"}</b> has been created and assigned to you as Organizer.<br/><br/>
            Please login to review and manage the event.<br/><br/>
            Regards,<br/>StarEvents Team";
                await _emailSender.SendEmailAsync(organizer.Email, subject, body ?? "");
            }

            TempData["Success"] = "Event created successfully and organizer notified!";
            return RedirectToAction("Events");
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            var categories = _context.Categories.ToList();
            ViewBag.Categories = categories;
            return View(new Category());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(Category model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = _context.Categories.ToList();
                TempData["Error"] = "Please fill in all required fields correctly.";
                return View(model);
            }

            if (_context.Categories.Any(c => c.Name == model.Name))
            {
                ViewBag.Categories = _context.Categories.ToList();
                TempData["Error"] = "This category name already exists.";
                return View(model);
            }

            _context.Categories.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Category \"{model.Name}\" created successfully!";

            ModelState.Clear();
            ViewBag.Categories = _context.Categories.ToList();
            return View(new Category());
        }

        [HttpGet]
        public IActionResult CreatePromoCode()
        {
            ViewBag.Organizers = _context.Users
                .Where(u => u.Role == "Organizer")
                .ToList();
            ViewBag.Events = _context.Events.ToList();
            ViewBag.PromoCodes = _context.PromoCodes
                .Include(p => p.Organizer)
                .Include(p => p.Event)
                .OrderByDescending(p => p.Id)
                .Take(10)
                .ToList();

            return View(new PromoCode());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePromoCode(PromoCode model)
        {
            ViewBag.Organizers = _context.Users
                .Where(u => u.Role == "Organizer")
                .ToList();
            ViewBag.Events = _context.Events.ToList();
            ViewBag.PromoCodes = _context.PromoCodes
                .Include(p => p.Organizer)
                .Include(p => p.Event)
                .OrderByDescending(p => p.Id)
                .Take(10)
                .ToList();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required fields correctly.";
                return View(model);
            }

            if (_context.PromoCodes.Any(p => p.Code == model.Code))
            {
                TempData["Error"] = "This promo code already exists.";
                return View(model);
            }

            model.CurrentUsage = 0;
            model.IsActive = true;

            if (model.Expiry < DateTime.Today)
            {
                TempData["Error"] = "Expiry date cannot be in the past.";
                return View(model);
            }

            _context.PromoCodes.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Promo code \"{model.Code}\" created successfully!";
            ModelState.Clear();
            return RedirectToAction("CreatePromoCode");
        }

        [HttpGet]
        public IActionResult CreateVenue()
        {
            ViewBag.Venues = _context.Venues
                .OrderByDescending(v => v.Id).Take(10).ToList();
            return View(new Venue());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVenue(Venue model)
        {
            ViewBag.Venues = _context.Venues
                .OrderByDescending(v => v.Id).Take(10).ToList();

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required fields correctly.";
                return View(model);
            }

            if (_context.Venues.Any(v => v.Name == model.Name && v.City == model.City))
            {
                TempData["Error"] = "This venue already exists in the specified city.";
                return View(model);
            }

            model.IsActive = true;

            _context.Venues.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Venue \"{model.Name}\" created successfully!";
            ModelState.Clear();
            return RedirectToAction("CreateVenue");
        }
    }
}