using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Authorization;
using WebApplication1.Contracts;
using Cinema.Business.Exceptions;
using Cinema.Business.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Policies.ManageMovies)]
    public class TmdbController(
        MovieImportService _importService,
        IValidator<ImportTmdbMovieRequest> _importValidator,
        IMapper _mapper) : ControllerBase
    {
        [HttpGet("search")]
        public async Task<ActionResult<List<TmdbSearchResultResponse>>> Search([FromQuery] string query)
        {
            var trimmed = query?.Trim() ?? string.Empty;
            if (trimmed.Length < 2 || trimmed.Length > 100)
                return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
                {
                    ["query"] = ["Query must be 2 to 100 characters."]
                }));

            try
            {
                return Ok(_mapper.Map<List<TmdbSearchResultResponse>>(await _importService.SearchAsync(trimmed)));
            }
            catch (TmdbUnavailableException)
            {
                return TmdbUnavailable();
            }
        }

        [HttpPost("import")]
        public async Task<ActionResult<MovieResponse>> Import([FromBody] ImportTmdbMovieRequest request)
        {
            var validationResult = _importValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            try
            {
                var (movie, created) = await _importService.ImportAsync(request.TmdbId);
                var response = _mapper.Map<MovieResponse>(movie);
                return created
                    ? CreatedAtAction("GetMovie", "Movie", new { id = movie.Id }, response)
                    : Ok(response);
            }
            catch (TmdbNotFoundException)
            {
                return NotFound(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Movie not found in TMDB.",
                    Detail = $"TMDB has no movie with id {request.TmdbId}."
                });
            }
            catch (TmdbUnavailableException)
            {
                return TmdbUnavailable();
            }
        }

        private ActionResult TmdbUnavailable() => StatusCode(StatusCodes.Status503ServiceUnavailable, new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "TMDB is unavailable.",
            Detail = "Could not get data from TMDB. Try again later."
        });
    }
}
