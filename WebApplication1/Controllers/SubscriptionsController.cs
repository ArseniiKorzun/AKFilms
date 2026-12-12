using AutoMapper;
using Cinema.Business.Dtos;
using Cinema.Business.Exceptions;
using Cinema.Business.Subscriptions;
using Cinema.Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Authorization;
using WebApplication1.Contracts;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController(
        IMediator _mediator,
        IValidator<SubscribeRequest> _subscribeValidator,
        IMapper _mapper) : ControllerBase
    {
        [HttpGet("plans")]
        [AllowAnonymous]
        public async Task<ActionResult<List<TariffPlanResponse>>> GetPlans()
        {
            var plans = await _mediator.Send(new GetPlansQuery());
            return Ok(_mapper.Map<List<TariffPlanResponse>>(plans));
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<SubscriptionStatusResponse>> Subscribe([FromBody] SubscribeRequest request)
        {
            var validationResult = _subscribeValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            try
            {
                var status = await _mediator.Send(new SubscribeCommand(userId.Value, request.PlanId));
                return Ok(_mapper.Map<SubscriptionStatusResponse>(status));
            }
            catch (PlanNotFoundException ex)
            {
                return Problem(ex.Message, statusCode: StatusCodes.Status404NotFound, title: "Tariff plan not found.");
            }
            catch (PlanNotPurchasableException ex)
            {
                return Problem(ex.Message, statusCode: StatusCodes.Status400BadRequest, title: "Tariff plan cannot be purchased.");
            }
            catch (SubscriptionConflictException ex)
            {
                return Problem(ex.Message, statusCode: StatusCodes.Status409Conflict, title: "Subscription conflict.");
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<SubscriptionStatusResponse>> GetMySubscription()
        {
            var userId = User.GetUserId();
            if (userId == null)
                return Unauthorized();

            var status = await _mediator.Send(new GetMySubscriptionQuery(userId.Value));
            return Ok(_mapper.Map<SubscriptionStatusResponse>(status));
        }

        [HttpGet("movies")]
        [AllowAnonymous]
        public async Task<ActionResult<List<MovieResponse>>> GetAvailableMovies()
        {
            var movies = await _mediator.Send(new GetAvailableMoviesQuery(User.GetUserId(), User.CanManageMovies()));
            return Ok(movies.Select(m => WithoutVideoLink(m)).ToList());
        }

        [HttpGet("movies/{id:int}")]
        [AllowAnonymous]
        public async Task<ActionResult<MovieResponse>> GetMovieForViewer(int id)
        {
            var userId = User.GetUserId();
            try
            {
                var movie = await _mediator.Send(new GetMovieForViewerQuery(userId, User.CanManageMovies(), id));
                if (movie == null)
                    return NotFound($"Movie with id {id} not found.");

                return Ok(_mapper.Map<MovieResponse>(movie));
            }
            catch (SubscriptionRequiredException ex)
            {
                if (userId == null)
                    return Problem(ex.Message, statusCode: StatusCodes.Status401Unauthorized, title: "Authentication required.");

                return Problem(ex.Message, statusCode: StatusCodes.Status403Forbidden, title: "Subscription required.");
            }
        }

        // Список фільмів не містить посилання на відео: воно видається лише через GetMovieForViewer.
        private MovieResponse WithoutVideoLink(Movie movie)
        {
            var response = _mapper.Map<MovieResponse>(movie);
            response.MovieUrl = null;
            return response;
        }
    }
}
