using AutoMapper;
using Cinema.Business.Dtos;
using Cinema.Business.Subscriptions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;
using WebApplication1.Authorization;
using WebApplication1.Contracts;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController(
        IMediator _mediator,
        StripeCheckoutService _checkoutService,
        IValidator<SubscribeRequest> _subscribeValidator,
        IConfiguration _configuration,
        IMapper _mapper,
        ILogger<PaymentsController> _logger) : ControllerBase
    {
        [HttpPost("checkout")]
        [Authorize]
        public async Task<ActionResult<CheckoutResponse>> CreateCheckout([FromBody] CheckoutRequest request)
        {
            var validationResult = _subscribeValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var plan = (await _mediator.Send(new Cinema.Business.Subscriptions.GetPlansQuery())).FirstOrDefault(p => p.Id == request.PlanId);
            if (plan == null)
                return Problem($"Tariff plan {request.PlanId} was not found.", statusCode: StatusCodes.Status404NotFound, title: "Tariff plan not found.");
            if (plan.DurationDays <= 0)
                return Problem($"Tariff plan '{plan.Name}' cannot be purchased.", statusCode: StatusCodes.Status400BadRequest, title: "Tariff plan cannot be purchased.");

            try
            {
                var url = await _checkoutService.CreateSessionAsync(plan, userId.Value, ResolveOrigin(request.Origin));
                _logger.LogInformation("Checkout session created for user {UserId}, plan {PlanId}", userId.Value, plan.Id);
                return Ok(new CheckoutResponse { Url = url });
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe checkout failed for user {UserId}, plan {PlanId}", userId.Value, plan.Id);
                return Problem("Payment provider is unavailable. Try again later.", statusCode: StatusCodes.Status502BadGateway, title: "Payment provider error.");
            }
        }

        // Викликає фронтенд після повернення з Stripe. Не залежить від webhook: статус оплати запитується у Stripe.
        [HttpPost("confirm")]
        [Authorize]
        public async Task<ActionResult<SubscriptionStatusResponse>> ConfirmCheckout([FromBody] ConfirmCheckoutRequest request)
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();
            if (string.IsNullOrWhiteSpace(request.SessionId) || !request.SessionId.StartsWith("cs_"))
                return Problem("Checkout session id is invalid.", statusCode: StatusCodes.Status400BadRequest, title: "Invalid session.");

            Session session;
            try
            {
                session = await _checkoutService.GetSessionAsync(request.SessionId);
            }
            catch (StripeException ex) when (ex.HttpStatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return Problem("Checkout session was not found.", statusCode: StatusCodes.Status404NotFound, title: "Session not found.");
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Stripe session lookup failed for user {UserId}", userId.Value);
                return Problem("Payment provider is unavailable. Try again later.", statusCode: StatusCodes.Status502BadGateway, title: "Payment provider error.");
            }

            // Сесія чужого користувача вважається неіснуючою.
            if (session.Metadata.GetValueOrDefault("userId") != userId.Value.ToString())
                return Problem("Checkout session was not found.", statusCode: StatusCodes.Status404NotFound, title: "Session not found.");

            if (session.PaymentStatus != "paid")
                return Problem("Payment is not completed yet.", statusCode: StatusCodes.Status409Conflict, title: "Payment not completed.");

            if (!int.TryParse(session.Metadata.GetValueOrDefault("planId"), out var planId))
                return Problem("Checkout session has no plan.", statusCode: StatusCodes.Status400BadRequest, title: "Invalid session.");

            await _mediator.Send(new ProcessPaidCheckoutCommand(session.Id, userId.Value, planId));
            var status = await _mediator.Send(new GetMySubscriptionQuery(userId.Value));
            return Ok(_mapper.Map<SubscriptionStatusResponse>(status));
        }

        // Повертаємо користувача туди, звідки почалась оплата, але лише на адреси зі списку ClientOrigins.
        private string ResolveOrigin(string requested)
        {
            var allowed = _configuration.GetSection("ClientOrigins").Get<string[]>() ?? [];
            var match = allowed.FirstOrDefault(o => string.Equals(o, requested?.TrimEnd('/'), StringComparison.OrdinalIgnoreCase));
            return match ?? allowed.FirstOrDefault() ?? "http://localhost:5173";
        }

        // Stripe викликає цей метод. Підпис перевіряється до будь-якої обробки; без підпису подія відхиляється.
        [HttpPost("stripe/webhook")]
        [AllowAnonymous]
        public async Task<IActionResult> StripeWebhook()
        {
            var signature = Request.Headers["Stripe-Signature"].ToString();
            if (string.IsNullOrEmpty(signature))
            {
                _logger.LogWarning("Stripe webhook rejected: missing signature header");
                return BadRequest();
            }

            var json = await new StreamReader(Request.Body).ReadToEndAsync();
            Event stripeEvent;
            try
            {
                stripeEvent = EventUtility.ConstructEvent(json, signature, _configuration["Stripe:WebhookSecret"], throwOnApiVersionMismatch: false);
            }
            catch (StripeException ex)
            {
                _logger.LogWarning("Stripe webhook rejected: {Reason}", ex.Message);
                return BadRequest();
            }

            if (stripeEvent.Type == "checkout.session.completed" && stripeEvent.Data.Object is Session session && session.PaymentStatus == "paid")
            {
                if (!int.TryParse(session.Metadata.GetValueOrDefault("userId"), out var userId) ||
                    !int.TryParse(session.Metadata.GetValueOrDefault("planId"), out var planId))
                {
                    _logger.LogWarning("Stripe event {EventId} has no subscription metadata", stripeEvent.Id);
                    return Ok();
                }

                await _mediator.Send(new ProcessPaidCheckoutCommand(session.Id, userId, planId));
            }

            return Ok();
        }
    }
}
