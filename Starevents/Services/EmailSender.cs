using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Starevents.Services
{
    // Implements contract for email sending, hiding SMTP details from callers.
    public class EmailSender : IEmailSender
    {
        private readonly string? _smtpServer;
        private readonly int _smtpPort;
        private readonly string? _smtpUser;
        private readonly string? _smtpPass;
        private readonly string? _fromEmail;
        private readonly ILogger<EmailSender>? _logger;

        public EmailSender(IConfiguration config, ILogger<EmailSender>? logger = null)
        {
            _smtpServer = config["Smtp:Server"];
            _smtpPort = int.TryParse(config["Smtp:Port"], out var port) ? port : 587;
            _smtpUser = config["Smtp:User"];
            _smtpPass = config["Smtp:Pass"];
            _fromEmail = config["Smtp:From"];
            _logger = logger;
        }

        /// <summary>
        /// Sends an email using SMTP configuration, supporting multiple attachments.
        /// </summary>
        /// <param name="toEmail">Recipient email address (must not be null or empty).</param>
        /// <param name="subject">Email subject.</param>
        /// <param name="htmlMessage">Email HTML body.</param>
        /// <param name="attachmentPaths">Optional list of file paths for attachments.</param>
        /// <exception cref="ArgumentNullException">If toEmail is null or empty.</exception>
        /// <exception cref="InvalidOperationException">If SMTP configuration is missing.</exception>
        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage, List<string>? attachmentPaths = null)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
                throw new ArgumentNullException(nameof(toEmail), "Recipient email must not be null or empty.");

            if (string.IsNullOrWhiteSpace(_smtpServer) ||
                string.IsNullOrWhiteSpace(_smtpUser) ||
                string.IsNullOrWhiteSpace(_smtpPass) ||
                string.IsNullOrWhiteSpace(_fromEmail))
            {
                var msg = $"SMTP configuration is missing. Server: {_smtpServer}, User: {_smtpUser}, Pass: {(_smtpPass != null ? "*****" : null)}, From: {_fromEmail}";
                _logger?.LogError(msg);
                throw new InvalidOperationException(msg);
            }

            using var smtp = new SmtpClient(_smtpServer, _smtpPort)
            {
                Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                EnableSsl = true
            };

            using var mail = new MailMessage(_fromEmail, toEmail)
            {
                Subject = subject ?? "",
                Body = htmlMessage ?? "",
                IsBodyHtml = true
            };

            if (attachmentPaths != null)
            {
                foreach (var path in attachmentPaths)
                {
                    if (!string.IsNullOrWhiteSpace(path))
                    {
                        mail.Attachments.Add(new Attachment(path));
                    }
                }
            }

            try
            {
                await smtp.SendMailAsync(mail);
                _logger?.LogInformation($"Email sent to {toEmail} with subject '{subject}'.");
            }
            catch (SmtpException ex)
            {
                _logger?.LogError(ex, $"Failed to send email to {toEmail}.");
                throw;
            }
        }
    }
}