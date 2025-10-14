using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Starevents.Data;
using Starevents.Models;
using Starevents.Services;
using Starevents.ViewModels;
using Stripe;
using Stripe.Checkout;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;

namespace Starevents.Controllers
{
    [Authorize(Roles = "Customer")]
    public class PaymentController : Controller
    {
        private readonly StareventsDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IStripePaymentService _stripePaymentService;
        private readonly IQRCodeGenerator _qrCodeGenerator;
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentController(
            StareventsDbContext context,
            IConfiguration configuration,
            IStripePaymentService stripePaymentService,
            IQRCodeGenerator qrCodeGenerator,
            IEmailSender emailSender,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _configuration = configuration;
            _stripePaymentService = stripePaymentService;
            _qrCodeGenerator = qrCodeGenerator;
            _emailSender = emailSender;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Checkout(int eventId, string? promoCode)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var evt = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (evt == null) return NotFound();

            decimal discountAmount = 0m;
            string discountDescription = "";

            var bestPromoCodes = await _context.PromoCodes
                .Where(p => p.IsActive && p.Expiry > DateTime.Now)
                .OrderByDescending(p => p.DiscountPercent + p.Discount)
                .Take(3)
                .Select(p => new PromoCodeViewModel
                {
                    Code = p.Code,
                    Description = p.Description ?? "",
                    DiscountAmount = p.Discount > 0 ? p.Discount : (evt.Price * p.DiscountPercent) / 100m
                }).ToListAsync();

            var allPromoCodes = await _context.PromoCodes
                .Where(p => p.IsActive && p.Expiry > DateTime.Now)
                .OrderByDescending(p => p.DiscountPercent + p.Discount)
                .Select(p => new PromoCodeViewModel
                {
                    Code = p.Code,
                    Description = p.Description ?? "",
                    DiscountAmount = p.Discount > 0 ? p.Discount : (evt.Price * p.DiscountPercent) / 100m
                }).ToListAsync();

            if (!string.IsNullOrWhiteSpace(promoCode))
            {
                var promo = allPromoCodes.FirstOrDefault(p => p.Code == promoCode);
                if (promo != null)
                {
                    discountAmount = promo.DiscountAmount;
                    discountDescription = promo.Description ?? "";
                }
            }

            var vm = new CheckoutViewModel
            {
                EventId = evt.Id,
                EventTitle = evt.Title ?? "",
                EventDate = evt.EventDate,
                VenueName = evt.Venue?.Name ?? "",
                Price = evt.Price,
                CustomerName = user.FullName ?? user.UserName ?? "",
                CustomerEmail = user.Email ?? "",
                PromoCode = promoCode ?? "",
                DiscountAmount = discountAmount,
                Status = "Pending",
                StripePublishableKey = _configuration["Stripe:PublishableKey"],
                BestPromoCodes = bestPromoCodes,
                AllPromoCodes = allPromoCodes
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCheckoutSession(int eventId, string? promoCode)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            var evt = await _context.Events
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (evt == null) return NotFound();

            decimal amount = evt.Price;
            if (!string.IsNullOrWhiteSpace(promoCode))
            {
                var promo = await _context.PromoCodes
                    .FirstOrDefaultAsync(p => p.Code == promoCode && p.IsActive && p.Expiry > DateTime.Now);
                if (promo != null)
                {
                    if (promo.DiscountPercent > 0)
                        amount -= (evt.Price * promo.DiscountPercent) / 100m;
                    if (promo.Discount > 0)
                        amount -= promo.Discount;
                    amount = Math.Max(amount, 0);
                }
            }

            var ticket = new Ticket
            {
                EventId = evt.Id,
                UserId = user.Id,
                BookingDate = DateTime.Now,
                Status = "Pending",
                PromoCode = promoCode ?? ""
            };
            _context.Tickets.Add(ticket);
            await _context.SaveChangesAsync();

            var metadata = new Dictionary<string, string> { { "ticketId", ticket.Id.ToString() } };
            var session = await _stripePaymentService.CreateCheckoutSessionAsync(
                evt.Title ?? "",
                evt.Description ?? "",
                amount,
                Url.Action("Confirm", "Payment", new { ticketId = ticket.Id }, Request.Scheme) ?? "",
                Url.Action("Checkout", "Payment", new { eventId = evt.Id }, Request.Scheme) ?? "",
                metadata
            );

            return Json(new { sessionId = session.Id });
        }

        [HttpGet]
        public async Task<IActionResult> Confirm(int ticketId)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Event).ThenInclude(e => e.Venue)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Id == ticketId);

            if (ticket == null || ticket.Event == null || ticket.User == null)
                return NotFound();

            if (ticket.Status != "Booked")
            {
                ticket.Status = "Booked";
                var payment = new Payment
                {
                    Amount = ticket.Event.Price,
                    Status = "Paid",
                    Date = DateTime.Now,
                    PaymentMethod = "Stripe",
                    TicketId = ticket.Id,
                    PaymentId = Guid.NewGuid().ToString()
                };
                _context.Payments.Add(payment);

                var qrFileName = $"ticket_{ticket.Id}_{Guid.NewGuid():N}.png";
                var qrPath = Path.Combine("wwwroot", "qrcodes", qrFileName);
                Directory.CreateDirectory(Path.GetDirectoryName(qrPath)!);
                var qrContent = $"TicketId:{ticket.Id}|User:{ticket.UserId}|Transaction:{payment.PaymentId}";
                _qrCodeGenerator.GenerateQRCode(qrContent, qrPath);
                ticket.QRCodePath = $"/qrcodes/{qrFileName}";

                await _context.SaveChangesAsync();

                await _emailSender.SendEmailAsync(
                    ticket.User.Email ?? "customer@email.com",
                    "Your Ticket Confirmation",
                    $@"Thank you for your purchase!<br/>
                        Event: {ticket.Event.Title}<br/>
                        Date: {ticket.Event.EventDate:yyyy-MM-dd}<br/>
                        Transaction ID: <b>{payment.PaymentId}</b><br/>
                        Please find your QR code attached.<br/>",
                    new List<string> { qrPath }
                );
            }

            var paymentObj = await _context.Payments
                .FirstOrDefaultAsync(p => p.TicketId == ticket.Id && p.Status == "Paid");

            var vm = new CheckoutViewModel
            {
                TicketId = ticket.Id,
                EventId = ticket.Event.Id,
                EventTitle = ticket.Event.Title ?? "",
                EventDate = ticket.Event.EventDate,
                VenueName = ticket.Event.Venue?.Name ?? "",
                Price = ticket.Event.Price,
                CustomerName = ticket.User.FullName ?? ticket.User.UserName ?? "",
                CustomerEmail = ticket.User.Email ?? "",
                Status = ticket.Status,
                TransactionId = paymentObj?.PaymentId ?? "",
                QRCodePath = ticket.QRCodePath ?? "",
                StripePublishableKey = _configuration["Stripe:PublishableKey"]
            };

            return View("Receipt", vm);
        }

        [HttpPost]
        [Route("payment/stripe-webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var stripeSecret = _configuration["Stripe:WebhookSecret"];

            Stripe.Event stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    stripeSecret
                );
            }
            catch (StripeException)
            {
                return BadRequest();
            }

            if (stripeEvent.Type == Events.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Session;
                if (session != null)
                {
                    var ticketIdStr = session.Metadata != null && session.Metadata.ContainsKey("ticketId")
                        ? session.Metadata["ticketId"]
                        : null;

                    if (int.TryParse(ticketIdStr, out int ticketId))
                    {
                        var ticket = await _context.Tickets
                            .Include(t => t.Event).ThenInclude(e => e.Venue)
                            .Include(t => t.User)
                            .FirstOrDefaultAsync(t => t.Id == ticketId);

                        if (ticket != null && ticket.Event != null && ticket.User != null)
                        {
                            ticket.Status = "Booked";
                            var payment = new Payment
                            {
                                Amount = ticket.Event.Price,
                                Status = "Paid",
                                Date = DateTime.Now,
                                PaymentMethod = "Stripe",
                                TicketId = ticket.Id,
                                PaymentId = session.Id
                            };
                            _context.Payments.Add(payment);

                            var qrFileName = $"ticket_{ticket.Id}_{Guid.NewGuid():N}.png";
                            var qrDir = Path.Combine("wwwroot", "qrcodes");
                            Directory.CreateDirectory(qrDir);
                            var qrPath = Path.Combine(qrDir, qrFileName);
                            var qrContent = $"TicketId:{ticket.Id}|User:{ticket.UserId}|Transaction:{session.Id}";
                            _qrCodeGenerator.GenerateQRCode(qrContent, qrPath);
                            ticket.QRCodePath = $"/qrcodes/{qrFileName}";

                            await _context.SaveChangesAsync();

                            await _emailSender.SendEmailAsync(
                                ticket.User.Email ?? "customer@email.com",
                                "Your Ticket Confirmation",
                                $@"Thank you for your purchase!<br/>
                                    Event: {ticket.Event.Title}<br/>
                                    Date: {ticket.Event.EventDate:yyyy-MM-dd}<br/>
                                    Transaction ID: <b>{session.Id}</b><br/>
                                    Please find your QR code attached.<br/>",
                                new List<string> { qrPath }
                            );
                        }
                    }
                }
            }

            return Ok();
        }
    }
}