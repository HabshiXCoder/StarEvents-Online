using System.Threading.Tasks;

namespace Starevents.Services
{
    // ABSTRACTION: Defines contract for email sending, hiding implementation.
    public interface IEmailSender
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlMessage, List<string>? attachmentPaths = null);
    }
}