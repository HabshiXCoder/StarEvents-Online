using Stripe.Checkout;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Starevents.Services
{
    public interface IStripePaymentService
    {
        Task<Session> CreateCheckoutSessionAsync(
            string eventName,
            string eventDesc,
            decimal amount,
            string successUrl,
            string cancelUrl,
            Dictionary<string, string>? metadata = null
        );
    }
}