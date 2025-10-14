using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Starevents.Data;
using Starevents.Models;
using Starevents.Services;
using Starevents.ViewModels;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace Starevents.Controllers
{
    [Authorize(Roles = "Customer")]
    public class CustomerController : Controller
    {
        private readonly StareventsDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailSender _emailSender;

        public CustomerController(StareventsDbContext context, UserManager<ApplicationUser> userManager, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var allTickets = await _context.Tickets
                .Include(t => t.Event).ThenInclude(e => e.Venue)
                .Include(t => t.Event).ThenInclude(e => e.Category)
                .Include(t => t.Event).ThenInclude(e => e.Organizer)
                .Include(t => t.Payment)
                .Where(t => t.UserId == user.Id)
                .OrderByDescending(t => t.BookingDate)
                .ToListAsync();

            var now = DateTime.Now;

            var upcomingTickets = allTickets
                .Where(t => t.Event != null && t.Event.EventDate >= now)
                .Select(t => new CustomerTicketItem
                {
                    Id = t.Id,
                    EventTitle = t.Event.Title ?? "",
                    EventDate = t.Event.EventDate,
                    VenueName = t.Event.Venue?.Name ?? "",
                    CategoryName = t.Event.Category?.Name ?? "",
                    Price = t.Event.Price,
                    Status = t.Status ?? "",
                    QRCodePath = t.QRCodePath ?? "",
                    PromoCode = t.PromoCode ?? "",
                    PaymentStatus = (t.Payment != null && t.Payment.Status == "Paid") ? "Paid" : "Unpaid",
                    BookingDate = t.BookingDate,
                    OrganizerName = t.Event.Organizer?.FullName ?? t.Event.Organizer?.UserName ?? ""
                }).ToList();

            var pastTickets = allTickets
                .Where(t => t.Event != null && t.Event.EventDate < now)
                .Select(t => new CustomerTicketItem
                {
                    Id = t.Id,
                    EventTitle = t.Event.Title ?? "",
                    EventDate = t.Event.EventDate,
                    VenueName = t.Event.Venue?.Name ?? "",
                    CategoryName = t.Event.Category?.Name ?? "",
                    Price = t.Event.Price,
                    Status = t.Status ?? "",
                    QRCodePath = t.QRCodePath ?? "",
                    PromoCode = t.PromoCode ?? "",
                    PaymentStatus = (t.Payment != null && t.Payment.Status == "Paid") ? "Paid" : "Unpaid",
                    BookingDate = t.BookingDate,
                    OrganizerName = t.Event.Organizer?.FullName ?? t.Event.Organizer?.UserName ?? ""
                }).ToList();

            var totalSpent = allTickets
                .Where(t => t.Event != null && t.Status == "Booked" && t.Payment != null && t.Payment.Status == "Paid")
                .Sum(t => t.Event.Price);

            var distinctEventsAttended = allTickets
                .Where(t => t.Status == "Booked")
                .Select(t => t.EventId)
                .Distinct()
                .Count();

            var lastTicketBookedDate = allTickets
                .OrderByDescending(t => t.BookingDate)
                .FirstOrDefault()?.BookingDate;

            var vm = new CustomerDashboardViewModel
            {
                CustomerName = user.FullName ?? user.UserName ?? "Customer",
                TotalTickets = allTickets.Count,
                TotalSpent = totalSpent,
                DistinctEventsAttended = distinctEventsAttended,
                LastTicketBookedDate = lastTicketBookedDate,
                UpcomingTickets = upcomingTickets,
                PastTickets = pastTickets
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> MyTickets()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var tickets = await _context.Tickets
                .Include(t => t.Event).ThenInclude(e => e.Venue)
                .Include(t => t.User)
                .Where(t => t.UserId == user.Id)
                .OrderByDescending(t => t.BookingDate)
                .ToListAsync();

            var payments = await _context.Payments
                .Where(p => tickets.Select(t => t.Id).Contains(p.TicketId))
                .ToListAsync();

            var viewModels = tickets.Select(t =>
            {
                var payment = payments.FirstOrDefault(p => p.TicketId == t.Id);
                return new MyTicketViewModel
                {
                    TicketId = t.Id,
                    EventTitle = t.Event?.Title ?? "",
                    EventDate = t.Event?.EventDate ?? DateTime.MinValue,
                    VenueName = t.Event?.Venue?.Name ?? "",
                    Price = t.Event?.Price ?? 0m,
                    Status = t.Status,
                    QRCodePath = t.QRCodePath ?? "",
                    PromoCode = t.PromoCode ?? "",
                    PaymentStatus = payment?.Status ?? "Unpaid",
                    RefundAmount = payment?.RefundAmount,
                    RefundDate = payment?.RefundDate,
                    TransactionId = payment?.PaymentId ?? ""
                };
            }).ToList();

            return View(viewModels);
        }

        // AJAX Cancel endpoint (for old modal/click-UI, can be removed if not used)
        [HttpPost]
        public async Task<IActionResult> CancelTicket([FromBody] CancelTicketDto dto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var ticket = await _context.Tickets
                .Include(t => t.Event)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == dto.TicketId && t.UserId == user.Id);

            if (ticket == null || ticket.Status == "Cancelled")
                return Json(new { success = false, message = "Ticket not found or already cancelled." });

            var payment = await _context.Payments.FirstOrDefaultAsync(p => p.TicketId == dto.TicketId);

            ticket.Status = "Cancelled";

            decimal refundAmount = 0;
            if (payment != null && payment.Status == "Paid")
            {
                refundAmount = Math.Round((payment.Amount * 0.92m), 2);
                payment.Status = "Refunded";
                payment.RefundAmount = refundAmount;
                payment.RefundDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            // Send refund confirmation email (same as before)
            string subject = $"Your Ticket Cancellation & Refund Confirmation – {ticket.Event?.Title ?? ""}";
            string body = $@"
                Dear {user.FullName ?? user.UserName},<br/>
                Your ticket for <b>{ticket.Event?.Title ?? ""}</b> on {ticket.Event?.EventDate:yyyy-MM-dd HH:mm} at <b>{ticket.Event?.Venue?.Name ?? ""}</b> has been cancelled.<br/>
                {(refundAmount > 0 ? $"A refund of <b>Rs. {refundAmount:N2}</b> (92% of the ticket price, 8% retained as service charge) will be processed back to your payment method.<br/>" : "No payment was made, so no refund will be issued.<br/>")}
                If you have any questions, please contact support.<br/>
                Thank you for using StarEvents.
            ";
            await _emailSender.SendEmailAsync(
                user.Email ?? "",
                subject,
                body
            );

            return Json(new { success = true, refund = refundAmount });
        }

        // Dedicated Cancel page GET (renamed to CancelTicketPage)
        [HttpGet]
        public async Task<IActionResult> CancelTicketPage(int ticketId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var ticket = await _context.Tickets
                .Include(t => t.Event).ThenInclude(e => e.Venue)
                .Include(t => t.User)
                .Include(t => t.Payment)
                .FirstOrDefaultAsync(t => t.Id == ticketId && t.UserId == user.Id);

            if (ticket == null || ticket.Status == "Cancelled")
                return View("CancelTicketResult", new CancelTicketResultViewModel
                {
                    Success = false,
                    Message = "Ticket not found or already cancelled."
                });

            var payment = ticket.Payment;
            decimal refundAmount = 0;
            if (payment != null && payment.Status == "Paid")
                refundAmount = Math.Round((payment.Amount * 0.92m), 2);

            var vm = new CancelTicketViewModel
            {
                TicketId = ticket.Id,
                EventTitle = ticket.Event?.Title ?? "",
                EventDate = ticket.Event?.EventDate ?? DateTime.MinValue,
                VenueName = ticket.Event?.Venue?.Name ?? "",
                Price = ticket.Event?.Price ?? 0m,
                Status = ticket.Status,
                PromoCode = ticket.PromoCode ?? "",
                PaymentStatus = payment?.Status ?? "Unpaid",
                RefundAmount = refundAmount
            };

            return View("CancelTicket", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelTicketConfirmed(int ticketId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var ticket = await _context.Tickets
                .Include(t => t.Event)
                .Include(t => t.User)
                .Include(t => t.Payment)
                .FirstOrDefaultAsync(t => t.Id == ticketId && t.UserId == user.Id);

            if (ticket == null || ticket.Status == "Cancelled")
                return View("CancelTicketResult", new CancelTicketResultViewModel
                {
                    Success = false,
                    Message = "Ticket not found or already cancelled."
                });

            var payment = ticket.Payment;
            ticket.Status = "Cancelled";

            decimal refundAmount = 0;
            if (payment != null && payment.Status == "Paid")
            {
                refundAmount = Math.Round(payment.Amount, 2); // 100% refund
                payment.Status = "Refunded";
                payment.RefundAmount = refundAmount;
                payment.RefundDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();

            // Send refund confirmation email (same logic as before)
            string subject = $"Your Ticket Cancellation & Refund Confirmation – {ticket.Event?.Title ?? ""}";
            string body = $@"
                Dear {user.FullName ?? user.UserName},<br/>
                Your ticket for <b>{ticket.Event?.Title ?? ""}</b> on {ticket.Event?.EventDate:yyyy-MM-dd HH:mm} at <b>{ticket.Event?.Venue?.Name ?? ""}</b> has been cancelled.<br/>
                {(refundAmount > 0 ? $"A refund of <b>Rs. {refundAmount:N2}</b> (100% Refund) will be processed back to your payment method.<br/>" : "No payment was made, so no refund will be issued.<br/>")}
                If you have any questions, please contact support.<br/>
                Thank you for using StarEvents.
            ";
            await _emailSender.SendEmailAsync(
                user.Email ?? "",
                subject,
                body
            );

            return View("CancelTicketResult", new CancelTicketResultViewModel
            {
                Success = true,
                Message = refundAmount > 0
                    ? $"Your ticket has been cancelled and a refund of Rs. {refundAmount:N2} will be processed."
                    : $"Your ticket has been cancelled. No refund issued since payment was not made."
            });
        }

        [HttpGet]
        public async Task<IActionResult> Events(int? categoryId, string? search, DateTime? date, decimal? maxPrice, bool onlyAvailable = false)
        {
            var query = _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.Organizer)
                .Include(e => e.Tickets)
                .Where(e => e.Status == "Active" && e.EventDate >= DateTime.Now);

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(e => e.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e =>
                    (e.Title ?? "").Contains(search) ||
                    (e.Description ?? "").Contains(search) ||
                    (e.Venue != null && (e.Venue.Name ?? "").Contains(search)) ||
                    (e.Organizer != null && ((e.Organizer.FullName ?? "").Contains(search) || (e.Organizer.UserName ?? "").Contains(search)))
                );

            if (date.HasValue)
                query = query.Where(e => e.EventDate.Date == date.Value.Date);

            if (maxPrice.HasValue && maxPrice.Value > 0)
                query = query.Where(e => e.Price <= maxPrice.Value);

            var events = await query.OrderBy(e => e.EventDate).ToListAsync();
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();

            var eventVMs = events.Select(e =>
            {
                var bookedCount = e.Tickets.Count(t => t.Status == "Booked");
                var capacity = e.Capacity;
                var remainingCapacity = capacity - bookedCount;
                var fewSeatsLeft = remainingCapacity <= Math.Max(5, capacity / 10) && remainingCapacity > 0;
                var isNew = (DateTime.Now - e.CreatedAt).TotalDays < 7;
                var canBook = remainingCapacity > 0;
                return new CustomerEventItem
                {
                    Id = e.Id,
                    Title = e.Title ?? "",
                    Description = e.Description ?? "",
                    EventDate = e.EventDate,
                    VenueName = e.Venue?.Name ?? "",
                    CategoryName = e.Category?.Name ?? "",
                    Price = e.Price,
                    Capacity = capacity,
                    RemainingCapacity = remainingCapacity,
                    FewSeatsLeft = fewSeatsLeft,
                    IsNew = isNew,
                    CanBook = canBook,
                    OrganizerName = e.Organizer?.FullName ?? e.Organizer?.UserName ?? ""
                };
            }).Where(ev => !onlyAvailable || ev.CanBook).ToList();

            var vm = new CustomerEventsViewModel
            {
                Events = eventVMs,
                Categories = categories.Select(c => new EventCategoryItem { Id = c.Id, Name = c.Name }).ToList(),
                SelectedCategoryId = categoryId,
                SearchQuery = search ?? "",
                SelectedDate = date,
                MaxPrice = maxPrice,
                OnlyAvailable = onlyAvailable
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> EventDetails(int eventId)
        {
            var evt = await _context.Events
                .Include(e => e.Venue)
                .Include(e => e.Category)
                .Include(e => e.Organizer)
                .Include(e => e.Tickets)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (evt == null) return NotFound();

            var bookedCount = evt.Tickets.Count(t => t.Status == "Booked");
            var capacity = evt.Capacity;
            var remainingCapacity = capacity - bookedCount;
            var fewSeatsLeft = remainingCapacity <= Math.Max(5, capacity / 10) && remainingCapacity > 0;
            var isNew = (DateTime.Now - evt.CreatedAt).TotalDays < 7;
            var canBook = remainingCapacity > 0;

            var vm = new CustomerEventDetailsViewModel
            {
                Id = evt.Id,
                Title = evt.Title ?? "",
                Description = evt.Description ?? "",
                EventDate = evt.EventDate,
                Price = evt.Price,
                VenueName = evt.Venue?.Name ?? "",
                CategoryName = evt.Category?.Name ?? "",
                OrganizerName = evt.Organizer?.FullName ?? evt.Organizer?.UserName ?? "",
                Capacity = capacity,
                RemainingCapacity = remainingCapacity,
                FewSeatsLeft = fewSeatsLeft,
                IsNew = isNew,
                Status = evt.Status ?? "",
                VenueLocation = evt.Venue?.Location ?? "",
                VenueAddress = evt.Venue?.Address ?? "",
                EventBannerUrl = "/img/event-default.jpg"
            };
            return View(vm);
        }
    }

    // DTO for AJAX cancel endpoint
    public class CancelTicketDto
    {
        public int TicketId { get; set; }
    }
}