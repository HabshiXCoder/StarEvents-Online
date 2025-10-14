using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Starevents.Data;
using Starevents.Models;
using Starevents.ViewModels;
using Starevents.Services;
using System.Linq;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.IO;

namespace Starevents.Controllers
{
    [Authorize(Roles = "Organizer")]
    public class OrganizerController : Controller
    {
        private readonly StareventsDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IQRCodeGenerator _qrCodeGenerator;
        private readonly IEmailSender _emailSender;

        public OrganizerController(
            StareventsDbContext context,
            UserManager<ApplicationUser> userManager,
            IQRCodeGenerator qrCodeGenerator,
            IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _qrCodeGenerator = qrCodeGenerator;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var allEvents = await _context.Events
                .Include(e => e.Venue)
                .Where(e => e.OrganizerId == user.Id)
                .ToListAsync();

            var now = DateTime.Now;

            var upcomingEvents = allEvents.Where(e => e.EventDate >= now).OrderBy(e => e.EventDate).ToList();
            var pastEvents = allEvents.Where(e => e.EventDate < now).OrderByDescending(e => e.EventDate).ToList();

            var promoCodes = await _context.PromoCodes
                .Include(p => p.Event)
                .Where(p => p.OrganizerId == user.Id)
                .OrderByDescending(p => p.Id)
                .Take(10)
                .ToListAsync();

            var eventIds = allEvents.Select(e => e.Id).ToList();

            var ticketsSold = await _context.Tickets
                .Where(t => eventIds.Contains(t.EventId))
                .CountAsync();

            var totalRevenue = await _context.Payments
                .Where(p => p.Ticket != null && eventIds.Contains(p.Ticket.EventId))
                .SumAsync(p => (decimal?)p.Amount) ?? 0;

            var vm = new OrganizerDashboardViewModel
            {
                TotalEvents = allEvents.Count,
                UpcomingEvents = upcomingEvents.Count,
                PastEvents = pastEvents.Count,
                TotalTicketsSold = ticketsSold,
                TotalRevenue = totalRevenue,
                UpcomingEventList = upcomingEvents,
                PastEventList = pastEvents,
                PromoCodeList = promoCodes
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> CreateEvent()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var vm = new CreateEventViewModel
            {
                Venues = await _context.Venues.Where(v => v.IsActive).ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                Organization = user.Organization ?? ""
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(CreateEventViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            model.Venues = await _context.Venues.Where(v => v.IsActive).ToListAsync();
            model.Categories = await _context.Categories.ToListAsync();
            model.Organization = user.Organization ?? "";

            if (!ModelState.IsValid)
                return View(model);

            var evt = new Event
            {
                Title = model.Title,
                EventDate = model.EventDate,
                VenueId = model.VenueId,
                CategoryId = model.CategoryId,
                Price = model.Price,
                Capacity = model.Capacity,
                Description = model.Description,
                Status = "Active",
                OrganizerId = user.Id,
                CreatedAt = DateTime.Now
            };

            _context.Events.Add(evt);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Event created successfully!";
            return RedirectToAction("Dashboard");
        }

        [HttpGet]
        public async Task<IActionResult> ManageEvents()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var events = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Where(e => e.OrganizerId == user.Id)
                .OrderByDescending(e => e.EventDate)
                .ToListAsync();

            var vm = new ManageEventsViewModel
            {
                Events = events,
                Venues = await _context.Venues.Where(v => v.IsActive).ToListAsync(),
                Categories = await _context.Categories.ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> EditEventAjax(CreateEventViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var evt = await _context.Events.FirstOrDefaultAsync(e => e.Id == model.Id && e.OrganizerId == user.Id);
            if (evt == null)
            {
                TempData["Error"] = "Event not found or you do not have permission.";
                return RedirectToAction("ManageEvents");
            }

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Validation failed. Please check your inputs.";
                return RedirectToAction("ManageEvents");
            }

            evt.Title = model.Title;
            evt.EventDate = model.EventDate;
            evt.VenueId = model.VenueId;
            evt.CategoryId = model.CategoryId;
            evt.Price = model.Price;
            evt.Capacity = model.Capacity;
            evt.Description = model.Description;

            _context.Events.Update(evt);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Event updated successfully!";
            return RedirectToAction("ManageEvents");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var evt = await _context.Events.FirstOrDefaultAsync(e => e.Id == id && e.OrganizerId == user.Id);
            if (evt == null)
            {
                TempData["Error"] = "Event not found or you do not have permission.";
                return RedirectToAction("ManageEvents");
            }

            _context.Events.Remove(evt);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Event deleted successfully!";
            return RedirectToAction("ManageEvents");
        }

        [HttpGet]
        public async Task<IActionResult> AddPromoCode()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var vm = new AddPromoCodeViewModel
            {
                Events = await _context.Events.Where(e => e.OrganizerId == user.Id).OrderByDescending(e => e.EventDate).ToListAsync(),
                PromoCodes = await _context.PromoCodes
                    .Include(p => p.Event)
                    .Where(p => p.OrganizerId == user.Id)
                    .OrderByDescending(p => p.Id)
                    .ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddPromoCode(AddPromoCodeViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            model.Events = await _context.Events.Where(e => e.OrganizerId == user.Id).OrderByDescending(e => e.EventDate).ToListAsync();
            model.PromoCodes = await _context.PromoCodes
                .Include(p => p.Event)
                .Where(p => p.OrganizerId == user.Id)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            if (!ModelState.IsValid)
                return View(model);

            if (_context.PromoCodes.Any(p => p.Code == model.Code && p.OrganizerId == user.Id))
            {
                TempData["Error"] = "A promo code with this code already exists.";
                return View(model);
            }

            var promo = new PromoCode
            {
                Code = model.Code,
                DiscountPercent = model.DiscountPercent,
                Discount = model.Discount,
                Expiry = model.Expiry,
                EventId = model.EventId,
                OrganizerId = user.Id,
                MaxUsage = model.MaxUsage,
                CurrentUsage = 0,
                IsActive = true
            };

            _context.PromoCodes.Add(promo);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Promo code created successfully!";
            return RedirectToAction("AddPromoCode");
        }

        [HttpPost]
        public async Task<IActionResult> EditPromoCodeAjax(PromoCode model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var promo = await _context.PromoCodes.FirstOrDefaultAsync(p => p.Id == model.Id && p.OrganizerId == user.Id);
            if (promo == null)
            {
                TempData["Error"] = "Promo code not found or you do not have permission.";
                return RedirectToAction("AddPromoCode");
            }

            promo.Code = model.Code;
            promo.DiscountPercent = model.DiscountPercent;
            promo.Discount = model.Discount;
            promo.Expiry = model.Expiry;
            promo.EventId = model.EventId;
            promo.MaxUsage = model.MaxUsage;
            promo.IsActive = model.IsActive;

            _context.PromoCodes.Update(promo);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Promo code updated successfully!";
            return RedirectToAction("AddPromoCode");
        }

        [HttpPost]
        public async Task<IActionResult> DeletePromoCode(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var promo = await _context.PromoCodes.FirstOrDefaultAsync(p => p.Id == id && p.OrganizerId == user.Id);
            if (promo == null)
            {
                TempData["Error"] = "Promo code not found or you do not have permission.";
                return RedirectToAction("AddPromoCode");
            }

            _context.PromoCodes.Remove(promo);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Promo code deleted successfully!";
            return RedirectToAction("AddPromoCode");
        }

        [HttpGet]
        public async Task<IActionResult> ManageVenues()
        {
            var vm = new ManageVenueViewModel
            {
                Venues = await _context.Venues.OrderByDescending(v => v.Id).ToListAsync()
            };
            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> AddVenue(ManageVenueViewModel model)
        {
            model.Venues = await _context.Venues.OrderByDescending(v => v.Id).ToListAsync();

            if (!ModelState.IsValid)
                return View("ManageVenue", model);

            var venue = new Venue
            {
                Name = model.Name,
                Location = model.Location,
                City = model.City,
                Country = model.Country,
                Capacity = model.Capacity,
                Address = model.Address,
                ContactInfo = model.ContactInfo,
                Description = model.Description,
                IsActive = true
            };

            _context.Venues.Add(venue);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Venue added successfully!";
            return RedirectToAction("ManageVenues");
        }

        [HttpPost]
        public async Task<IActionResult> EditVenueAjax(Venue model)
        {
            var venue = await _context.Venues.FirstOrDefaultAsync(v => v.Id == model.Id);
            if (venue == null)
            {
                TempData["Error"] = "Venue not found.";
                return RedirectToAction("ManageVenues");
            }

            venue.Name = model.Name;
            venue.Location = model.Location;
            venue.City = model.City;
            venue.Country = model.Country;
            venue.Capacity = model.Capacity;
            venue.Address = model.Address;
            venue.ContactInfo = model.ContactInfo;
            venue.Description = model.Description;
            venue.IsActive = model.IsActive;

            _context.Venues.Update(venue);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Venue updated successfully!";
            return RedirectToAction("ManageVenues");
        }

        [HttpPost]
        public async Task<IActionResult> DeleteVenue(int id)
        {
            var venue = await _context.Venues.FirstOrDefaultAsync(v => v.Id == id);
            if (venue == null)
            {
                TempData["Error"] = "Venue not found.";
                return RedirectToAction("ManageVenues");
            }

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Venue deleted successfully!";
            return RedirectToAction("ManageVenues");
        }

        [HttpGet]
        public async Task<IActionResult> Reports()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var events = await _context.Events
                .Where(e => e.OrganizerId == user.Id)
                .ToListAsync();

            var eventIds = events.Select(e => e.Id).ToList();

            var tickets = await _context.Tickets
                .Where(t => eventIds.Contains(t.EventId))
                .ToListAsync();

            var payments = await _context.Payments
                .Where(p => p.Ticket != null && eventIds.Contains(p.Ticket.EventId))
                .ToListAsync();

            var promoCodes = await _context.PromoCodes
                .Where(p => p.OrganizerId == user.Id)
                .ToListAsync();

            var vm = new OrganizerReportsViewModel
            {
                TotalEvents = events.Count,
                TotalTicketsSold = tickets.Count,
                TotalRevenue = payments.Sum(p => p.Amount),
                TotalPromoUsed = promoCodes.Sum(p => p.CurrentUsage)
            };

            foreach (var evt in events)
            {
                var evtTickets = tickets.Where(t => t.EventId == evt.Id).ToList();
                var evtPayments = payments.Where(p => p.Ticket != null && p.Ticket.EventId == evt.Id).ToList();
                var evtPromoUsed = promoCodes.Where(p => p.EventId == evt.Id).Sum(p => p.CurrentUsage);

                vm.EventReports.Add(new EventReportItem
                {
                    EventTitle = evt.Title,
                    EventDate = evt.EventDate,
                    TicketsSold = evtTickets.Count,
                    Revenue = evtPayments.Sum(p => p.Amount),
                    PromoUsed = evtPromoUsed,
                    Status = evt.Status
                });
            }

            foreach (var promo in promoCodes)
            {
                var evtTitle = promo.EventId.HasValue
                    ? events.FirstOrDefault(e => e.Id == promo.EventId.Value)?.Title ?? "All"
                    : "All";

                vm.PromoReports.Add(new PromoReportItem
                {
                    Code = promo.Code,
                    EventTitle = evtTitle,
                    CurrentUsage = promo.CurrentUsage,
                    MaxUsage = promo.MaxUsage,
                    DiscountPercent = promo.DiscountPercent,
                    FlatDiscount = promo.Discount,
                    IsActive = promo.IsActive
                });
            }

            return View(vm);
        }

        // ----------- QR & Ticket Management Logic -----------

        [HttpGet]
        public async Task<IActionResult> ManageTickets(int? eventId, string? customer)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var events = await _context.Events
                .Where(e => e.OrganizerId == user.Id)
                .OrderBy(e => e.EventDate)
                .Select(e => new ManageTicketsViewModel.EventItem
                {
                    Id = e.Id,
                    Title = e.Title,
                    Capacity = e.Capacity,
                    BookedTickets = _context.Tickets.Count(t => t.EventId == e.Id && t.Status == "Booked")
                }).ToListAsync();

            var eventIds = events.Select(ev => ev.Id).ToList();

            var ticketsQuery = _context.Tickets
                .Include(t => t.Event)
                .Include(t => t.User)
                .Where(t => eventIds.Contains(t.EventId))
                .AsQueryable();

            if (eventId.HasValue)
                ticketsQuery = ticketsQuery.Where(t => t.EventId == eventId.Value);

            if (!string.IsNullOrWhiteSpace(customer))
                ticketsQuery = ticketsQuery.Where(t =>
                    (t.User != null && ((t.User.FullName ?? "").Contains(customer) || (t.User.Email ?? "").Contains(customer)))
                );

            var tickets = await ticketsQuery.ToListAsync();

            var ticketItems = tickets.Select(t => new ManageTicketsViewModel.TicketItem
            {
                Id = t.Id,
                EventTitle = t.Event?.Title ?? "N/A",
                CustomerName = t.User?.FullName ?? "N/A",
                CustomerEmail = t.User?.Email ?? "N/A",
                BookingDate = t.BookingDate,
                Status = t.Status ?? "N/A",
                QRCodePath = t.QRCodePath ?? "",
                Price = t.Payment?.Amount,
                PromoCode = t.PromoCode ?? "N/A"
            }).ToList();

            var vm = new ManageTicketsViewModel
            {
                Tickets = ticketItems,
                Events = events,
                SelectedEventId = eventId,
                SearchCustomer = customer ?? ""
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> BookTicket(int eventId, string userId, string? promoCode = null)
        {
            var evt = await _context.Events.FindAsync(eventId);
            var user = await _context.Users.FindAsync(userId);
            if (evt == null || user == null)
                return NotFound();

            var bookedCount = await _context.Tickets.CountAsync(t => t.EventId == eventId && t.Status == "Booked");
            if (bookedCount >= evt.Capacity)
            {
                TempData["Error"] = "Event is fully booked.";
                return RedirectToAction("ManageTickets");
            }

            var ticket = new Ticket
            {
                EventId = eventId,
                UserId = userId,
                BookingDate = DateTime.Now,
                Status = "Booked",
                Event = evt,
                User = user,
                PromoCode = promoCode
            };

            var qrContent = $"Ticket:{ticket.Id}|Event:{evt.Title}|User:{user.Email}|Date:{ticket.BookingDate:yyyy-MM-dd HH:mm}|Promo:{promoCode ?? "N/A"}";
            var qrFileName = $"ticket_{Guid.NewGuid():N}.png";
            var qrPath = $"/qrcodes/{qrFileName}";
            var saveDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "qrcodes");
            Directory.CreateDirectory(saveDir);
            var savePath = Path.Combine(saveDir, qrFileName);
            _qrCodeGenerator.GenerateQRCode(qrContent, savePath);
            ticket.QRCodePath = qrPath;

            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var subject = $"Your Ticket for {evt.Title}";
            var body = $@"Dear {user.FullName},<br/>
Your ticket for <b>{evt.Title}</b> is booked.<br/>
Date: <b>{evt.EventDate:yyyy-MM-dd}</b><br/>
Please find your QR code attached.<br/>";

            // FIX: Pass List<string> for attachmentPaths
            if (string.IsNullOrWhiteSpace(user.Email)) throw new Exception("User email is null or empty.");
            await _emailSender.SendEmailAsync(user.Email, subject, body, new List<string> { savePath });

            TempData["Success"] = "Ticket booked and confirmation email sent!";
            return RedirectToAction("ManageTickets");
        }
    }
}