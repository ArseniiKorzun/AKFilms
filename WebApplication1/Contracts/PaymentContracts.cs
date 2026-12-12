namespace WebApplication1.Contracts
{
    public class CheckoutRequest : SubscribeRequest
    {
        // Адреса, з якої почалась оплата: туди Stripe поверне користувача.
        public string Origin { get; set; }
    }

    public class ConfirmCheckoutRequest
    {
        public string SessionId { get; set; }
    }

    public class CheckoutResponse
    {
        public string Url { get; set; }
    }
}
