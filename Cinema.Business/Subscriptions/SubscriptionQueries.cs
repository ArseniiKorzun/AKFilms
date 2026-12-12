using System.Linq.Expressions;
using Cinema.Business.Dtos;
using Cinema.Business.Exceptions;
using Cinema.Business.Services;
using Cinema.DataAccess.Repositories;
using Cinema.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Cinema.Business.Subscriptions
{
    public record GetPlansQuery : IRequest<List<TariffPlan>>;

    public class GetPlansQueryHandler(ITariffPlanRepository _planRepository) : IRequestHandler<GetPlansQuery, List<TariffPlan>>
    {
        public Task<List<TariffPlan>> Handle(GetPlansQuery request, CancellationToken cancellationToken) => _planRepository.GetAllAsync();
    }

    public record GetMySubscriptionQuery(int UserId) : IRequest<SubscriptionStatusDto>;

    public class GetMySubscriptionQueryHandler(ISubscriptionRepository _subscriptionRepository) : IRequestHandler<GetMySubscriptionQuery, SubscriptionStatusDto>
    {
        public async Task<SubscriptionStatusDto> Handle(GetMySubscriptionQuery request, CancellationToken cancellationToken) =>
            SubscriptionStatusFactory.From(await _subscriptionRepository.GetByUserIdAsync(request.UserId), DateTime.UtcNow);
    }

    // Фільми, доступні за рівнем підписки. Посилання на відео тут не віддаються.
    public record GetAvailableMoviesQuery(int? UserId, bool IncludeUnpublished) : IRequest<List<Movie>>;

    public class GetAvailableMoviesQueryHandler(
        IMovieRepository _movieRepository,
        SubscriptionAccessService _accessService) : IRequestHandler<GetAvailableMoviesQuery, List<Movie>>
    {
        public async Task<List<Movie>> Handle(GetAvailableMoviesQuery request, CancellationToken cancellationToken)
        {
            var tier = await _accessService.GetEffectiveTierAsync(request.UserId);
            Expression<Func<Movie, bool>> predicate = m => (request.IncludeUnpublished || m.IsPublished) && m.RequiredTier <= tier;
            return await _movieRepository.GetAsync(predicate);
        }
    }

    // Один фільм з посиланням на відео. Якщо рівень підписки недостатній, кидає SubscriptionRequiredException.
    public record GetMovieForViewerQuery(int? UserId, bool IncludeUnpublished, int MovieId) : IRequest<Movie>;

    public class GetMovieForViewerQueryHandler(
        IMovieRepository _movieRepository,
        SubscriptionAccessService _accessService,
        ILogger<GetMovieForViewerQueryHandler> _logger) : IRequestHandler<GetMovieForViewerQuery, Movie>
    {
        public async Task<Movie> Handle(GetMovieForViewerQuery request, CancellationToken cancellationToken)
        {
            var movie = await _movieRepository.GetByIdAsync(request.MovieId);
            if (movie == null || (!movie.IsPublished && !request.IncludeUnpublished))
                return null;

            var tier = await _accessService.GetEffectiveTierAsync(request.UserId);
            if (!SubscriptionAccessService.CanView(movie.RequiredTier, tier))
            {
                _logger.LogWarning("Movie {MovieId} access denied for user {UserId}: requires {RequiredTier}, has {Tier}", movie.Id, request.UserId, movie.RequiredTier, tier);
                throw new SubscriptionRequiredException(movie.RequiredTier);
            }

            _logger.LogInformation("Movie {MovieId} access granted for user {UserId} with tier {Tier}", movie.Id, request.UserId, tier);
            return movie;
        }
    }
}
