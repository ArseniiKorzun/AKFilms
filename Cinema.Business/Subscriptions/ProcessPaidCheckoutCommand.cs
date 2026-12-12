using Cinema.DataAccess.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Cinema.Business.Subscriptions
{
    // Активує підписку після підтвердженої оплати. Ключ — ID сесії Checkout: webhook і підтвердження з браузера не дають подвійного продовження.
    public record ProcessPaidCheckoutCommand(string SessionId, int UserId, int PlanId) : IRequest<bool>;

    public class ProcessPaidCheckoutCommandHandler(
        IStripeEventRepository _stripeEventRepository,
        IMediator _mediator,
        ILogger<ProcessPaidCheckoutCommandHandler> _logger) : IRequestHandler<ProcessPaidCheckoutCommand, bool>
    {
        public async Task<bool> Handle(ProcessPaidCheckoutCommand request, CancellationToken cancellationToken)
        {
            if (!await _stripeEventRepository.TryAddAsync(request.SessionId))
            {
                _logger.LogInformation("Checkout session {SessionId} already processed, skipped", request.SessionId);
                return false;
            }

            try
            {
                await _mediator.Send(new SubscribeCommand(request.UserId, request.PlanId), cancellationToken);
            }
            catch (Exception)
            {
                // Знімаємо позначку, щоб Stripe повторив доставку після помилки.
                await _stripeEventRepository.RemoveAsync(request.SessionId);
                _logger.LogWarning("Checkout session {SessionId} failed for user {UserId}, will be retried", request.SessionId, request.UserId);
                throw;
            }

            _logger.LogInformation("Checkout session {SessionId} activated plan {PlanId} for user {UserId}", request.SessionId, request.PlanId, request.UserId);
            return true;
        }
    }
}
