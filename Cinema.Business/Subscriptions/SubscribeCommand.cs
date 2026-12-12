using Cinema.Business.Dtos;
using Cinema.Business.Exceptions;
using Cinema.DataAccess.Repositories;
using Cinema.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Cinema.Business.Subscriptions
{
    // Оформлює підписку або продовжує чинну. Тариф і тривалість беруться з БД, а не з запиту.
    public record SubscribeCommand(int UserId, int PlanId) : IRequest<SubscriptionStatusDto>;

    public class SubscribeCommandHandler(
        ITariffPlanRepository _planRepository,
        ISubscriptionRepository _subscriptionRepository,
        ILogger<SubscribeCommandHandler> _logger) : IRequestHandler<SubscribeCommand, SubscriptionStatusDto>
    {
        public async Task<SubscriptionStatusDto> Handle(SubscribeCommand request, CancellationToken cancellationToken)
        {
            var plan = await _planRepository.GetByIdAsync(request.PlanId);
            if (plan == null)
            {
                _logger.LogWarning("Subscription rejected: plan {PlanId} not found for user {UserId}", request.PlanId, request.UserId);
                throw new PlanNotFoundException(request.PlanId);
            }
            if (plan.DurationDays <= 0)
            {
                _logger.LogWarning("Subscription rejected: plan {PlanName} is not purchasable, user {UserId}", plan.Name, request.UserId);
                throw new PlanNotPurchasableException(plan.Name);
            }

            var now = DateTime.UtcNow;
            var subscription = await _subscriptionRepository.GetByUserIdAsync(request.UserId);
            if (subscription == null)
            {
                subscription = new UserSubscription { UserId = request.UserId, StartsAt = now, EndsAt = now.AddDays(plan.DurationDays) };
                _subscriptionRepository.Add(subscription);
            }
            else
            {
                // Невикористані дні не втрачаються: продовження відліковується від поточної дати закінчення.
                var expired = subscription.EndsAt <= now;
                subscription.StartsAt = expired ? now : subscription.StartsAt;
                subscription.EndsAt = (expired ? now : subscription.EndsAt).AddDays(plan.DurationDays);
            }
            subscription.PlanId = plan.Id;
            subscription.Plan = plan;

            try
            {
                await _subscriptionRepository.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                _logger.LogWarning("Subscription conflict for user {UserId}: concurrent change", request.UserId);
                throw new SubscriptionConflictException();
            }

            _logger.LogInformation("Subscription for user {UserId} set to {Tier} until {EndsAt:u}", request.UserId, plan.Tier, subscription.EndsAt);
            return SubscriptionStatusFactory.From(subscription, now);
        }
    }
}
