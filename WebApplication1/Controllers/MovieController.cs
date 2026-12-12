using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebApplication1.Authorization;
using WebApplication1.Contracts;
using Cinema.Domain.Entities;
using Cinema.Business.Dtos;
using Cinema.Business.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MovieController(
        MovieService _movieService,
        MovieSessionService _sessionService,
        IValidator<CreateMovieRequest> _createValidator,
        IValidator<UpdateMovieRequest> _updateValidator,
        SubscriptionAccessService _accessService,
        IMapper _mapper,
        ILogger<MovieController> _logger) : ControllerBase
    {
        [HttpGet("movies")]
        public async Task<ActionResult<List<MovieResponse>>> GetAllMovies()
        {
            var includeUnpublished = User.CanManageMovies();
            var movies = await _movieService.GetAllAsync(includeUnpublished);
            var tier = await _accessService.GetEffectiveTierAsync(User.GetUserId());
            _logger.LogInformation("Return list of movies to user");
            return Ok(movies.Select(m => ToResponse(m, tier)).ToList());
        }

        [HttpGet("movies/search")]
        public async Task<ActionResult<List<MovieResponse>>> SearchMovies([FromQuery] MovieSearchRequest request)
        {
            var movies = await _movieService.SearchAsync(_mapper.Map<MovieSearchDto>(request), User.CanManageMovies());
            var tier = await _accessService.GetEffectiveTierAsync(User.GetUserId());
            _logger.LogInformation("Return list of movies with condition to user");
            return Ok(movies.Select(m => ToResponse(m, tier)).ToList());
        }

        [HttpGet("movies/{id:int}")]
        public async Task<ActionResult<MovieResponse>> GetMovie(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null || (!movie.IsPublished && !User.CanManageMovies()))
            {
                _logger.LogError("Movie {MovieId} is not found", id);
                return NotFound($"Movie with id {id} not found.");
            }

            _logger.LogInformation("Return movie {MovieId} to user", id);
            return Ok(ToResponse(movie, await _accessService.GetEffectiveTierAsync(User.GetUserId())));
        }

        // Посилання на відео видається лише тим, у кого рівень підписки дозволяє перегляд фільму.
        private MovieResponse ToResponse(Movie movie, SubscriptionTier tier)
        {
            var response = _mapper.Map<MovieResponse>(movie);
            if (!SubscriptionAccessService.CanView(movie.RequiredTier, tier))
                response.MovieUrl = null;
            return response;
        }

        [HttpPost("movies")]
        [Authorize(Policy = Policies.ManageMovies)]
        public async Task<ActionResult<MovieResponse>> AddMovie([FromBody] CreateMovieRequest request)
        {
            var validationResult = _createValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var movie = _mapper.Map<Movie>(request);
            await _movieService.AddAsync(movie);
            _logger.LogInformation("Movie {MovieId} is created", movie.Id);
            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, _mapper.Map<MovieResponse>(movie));
        }

        [HttpPut("movies/{id:int}")]
        [Authorize(Policy = Policies.ManageMovies)]
        public async Task<ActionResult<MovieResponse>> UpdateMovie(int id, [FromBody] UpdateMovieRequest request)
        {
            var validationResult = _updateValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null)
            {
                _logger.LogError("Movie {MovieId} is not found", id);
                return NotFound($"Movie with id {id} not found.");
            }

            _mapper.Map(request, movie);
            await _movieService.UpdateAsync(movie);
            _logger.LogInformation("Movie {MovieId} updated", id);
            return Ok(_mapper.Map<MovieResponse>(movie));
        }

        [HttpPatch("movies/{id:int}/publication")]
        [Authorize(Policy = Policies.PublishMovies)]
        public async Task<ActionResult<MovieResponse>> SetPublication(int id, [FromBody] PublishMovieRequest request)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null)
            {
                _logger.LogError("Movie {MovieId} is not found", id);
                return NotFound($"Movie with id {id} not found.");
            }

            movie.IsPublished = request.IsPublished;
            await _movieService.UpdateAsync(movie);
            _logger.LogInformation("Movie {MovieId} publication set to {IsPublished}", id, request.IsPublished);
            return Ok(_mapper.Map<MovieResponse>(movie));
        }

        [HttpDelete("movies/{id:int}")]
        [Authorize(Policy = Policies.AdminOnly)]
        public async Task<ActionResult> DeleteMovie(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);
            if (movie == null)
            {
                _logger.LogError("Movie {MovieId} is not found", id);
                return NotFound($"Movie with id {id} not found.");
            }

            if (await _sessionService.HasUpcomingForMovieAsync(id))
            {
                _logger.LogWarning("Delete rejected: movie {MovieId} has upcoming sessions", id);
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Movie has upcoming sessions.",
                    Detail = $"Movie with id {id} has upcoming sessions. Delete them before removing the movie."
                });
            }

            await _movieService.DeleteAsync(movie);
            _logger.LogInformation("Movie {MovieId} deleted", id);
            return NoContent();
        }
    }
}
