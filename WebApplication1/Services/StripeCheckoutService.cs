using Cinema.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;

namespace WebApplication1.Services
{
    public class StripeCheckoutService(IConfiguration _configuration)
    {
        // Ціна береться з тарифу в БД. Метадані потрібні webhook, щоб знати, кому і який тариф активувати.
        public async Task<string> CreateSessionAsync(TariffPlan plan, int userId, string origin)
        {
            var options = new SessionCreateOptions
            {
                Mode = "payment",
                SuccessUrl = $"{origin}/subscription/success?session_id={{CHECKOUT_SESSION_ID}}",
                CancelUrl = $"{origin}/subscription/cancel",
                ClientReferenceId = userId.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    ["userId"] = userId.ToString(),
                    ["planId"] = plan.Id.ToString(),
                },
                LineItems =
                [
                    new SessionLineItemOptions
                    {
                        Quantity = 1,
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "usd",
                            UnitAmountDecimal = plan.Price * 100m,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"{plan.Name} subscription ({plan.DurationDays} days)",
                            },
                        },
                    },
                ],
            };

            var session = await new SessionService().CreateAsync(options, RequestOptions());
            return session.Url;
        }

        // Сесію запитуємо у Stripe напряму, тому статус оплати перевіряється на сервері, а не з браузера.
        public Task<Session> GetSessionAsync(string sessionId) => new SessionService().GetAsync(sessionId, null, RequestOptions());

        private RequestOptions RequestOptions() => new() { ApiKey = _configuration["Stripe:SecretKey"] };
    }
}
