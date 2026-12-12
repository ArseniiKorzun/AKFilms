using System.Security.Claims;
using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Cinema.Business.Services;
using Cinema.Domain.Entities;
using WebApplication1.Authorization;
using WebApplication1.Contracts;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MovieSuggestionsController(
        MovieSuggestionService _suggestionService,
        IValidator<CreateMovieSuggestionRequest> _createValidator,
        IValidator<UpdateSuggestionStatusRequest> _statusValidator,
        IMapper _mapper) : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<MovieSuggestionResponse>> Create([FromBody] CreateMovieSuggestionRequest request)
        {
            var validationResult = _createValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var userId = CurrentUserId();
            if (userId == null)
                return Unauthorized();

            var suggestion = new MovieSuggestion
            {
                Title = request.Title.Trim(),
                UserId = userId.Value,
                Status = SuggestionStatus.Pending,
                CreatedAt = DateTime.UtcNow,
            };
            await _suggestionService.AddAsync(suggestion);
            var created = await _suggestionService.GetByIdAsync(suggestion.Id);
            return CreatedAtAction(nameof(GetMine), _mapper.Map<MovieSuggestionResponse>(created));
        }

        [HttpGet("mine")]
        public async Task<ActionResult<List<MovieSuggestionResponse>>> GetMine()
        {
            var userId = CurrentUserId();
            if (userId == null)
                return Unauthorized();

            return Ok(_mapper.Map<List<MovieSuggestionResponse>>(await _suggestionService.GetByUserAsync(userId.Value)));
        }

        [HttpGet]
        [Authorize(Policy = Policies.ManageMovies)]
        public async Task<ActionResult<List<MovieSuggestionResponse>>> GetAll()
        {
            return Ok(_mapper.Map<List<MovieSuggestionResponse>>(await _suggestionService.GetAllAsync()));
        }

        [HttpPatch("{id:int}/status")]
        [Authorize(Policy = Policies.ManageMovies)]
        public async Task<ActionResult<MovieSuggestionResponse>> SetStatus(int id, [FromBody] UpdateSuggestionStatusRequest request)
        {
            var validationResult = _statusValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var suggestion = await _suggestionService.GetByIdAsync(id);
            if (suggestion == null)
                return NotFound($"Suggestion with id {id} not found.");

            if (suggestion.Status != SuggestionStatus.Pending)
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Decision already made.",
                    Detail = $"Suggestion {id} is already {suggestion.Status}. A decision can be made only once."
                });

            await _suggestionService.DecideAsync(suggestion, Enum.Parse<SuggestionStatus>(request.Status));
            return Ok(_mapper.Map<MovieSuggestionResponse>(suggestion));
        }

        private int? CurrentUserId() =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    }
}
