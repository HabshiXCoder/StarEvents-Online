using Stripe;
using Stripe.Checkout;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Configuration;

namespace Starevents.Services
{
    public class StripePaymentService : IStripePaymentService
    {
        public StripePaymentService(IConfiguration config)
        {
            StripeConfiguration.ApiKey = config["Stripe:SecretKey"];
        }

        public async Task<Session> CreateCheckoutSessionAsync(
            string eventName,
            string eventDesc,
            decimal amount,
            string successUrl,
            string cancelUrl,
            Dictionary<string, string>? metadata = null
        )
        {
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(amount * 100),
                            Currency = "lKR",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = eventName,
                                Description = eventDesc
                            }
                        },
                        Quantity = 1
                    }
                },
                Mode = "payment",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl
            };
            if (metadata != null)
                options.Metadata = metadata;

            var service = new SessionService();
            return await service.CreateAsync(options);
        }
    }
}