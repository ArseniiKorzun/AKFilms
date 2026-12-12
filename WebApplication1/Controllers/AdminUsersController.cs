using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Authorization;
using WebApplication1.Contracts;
using Cinema.Business.Services;
using Cinema.Domain.Entities;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Policy = Policies.AdminOnly)]
    public class AdminUsersController(
        IdentityAuthService _identityAuthService,
        IValidator<AssignRoleRequest> _assignRoleValidator,
        IMapper _mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<UserProfileResponse>>> GetAll()
        {
            var users = await _identityAuthService.GetAllAsync();
            return Ok(await ToResponsesAsync(users));
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<UserProfileResponse>>> Search([FromQuery] string query)
        {
            var trimmed = query?.Trim() ?? string.Empty;
            if (trimmed.Length < 2 || trimmed.Length > 100)
                return ValidationProblem(new ValidationProblemDetails(new Dictionary<string, string[]>
                {
                    ["query"] = ["Query must be 2 to 100 characters."]
                }));

            return Ok(await ToResponsesAsync(await _identityAuthService.SearchAsync(trimmed)));
        }

        [HttpGet("{id:int}", Name = "GetById")]
        public async Task<ActionResult<UserProfileResponse>> GetById(int id)
        {
            var user = await _identityAuthService.GetProfileAsync(id);
            if (user == null)
                return NotFound($"User with id {id} not found.");

            return Ok(await ToResponseAsync(user));
        }

        [HttpPost("{id:int}/roles")]
        public async Task<ActionResult<UserProfileResponse>> AddRole(int id, [FromBody] AssignRoleRequest request)
        {
            var validationResult = _assignRoleValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var user = await _identityAuthService.GetProfileAsync(id);
            if (user == null)
                return NotFound($"User with id {id} not found.");

            var result = await _identityAuthService.AddRoleAsync(user, request.Role);
            if (!result.Succeeded)
                return RoleChangeRejected(result);

            return Ok(await ToResponseAsync(user));
        }

        [HttpDelete("{id:int}/roles/{role}")]
        public async Task<ActionResult<UserProfileResponse>> RemoveRole(int id, string role)
        {
            var validationResult = _assignRoleValidator.Validate(new AssignRoleRequest { Role = role });
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var user = await _identityAuthService.GetProfileAsync(id);
            if (user == null)
                return NotFound($"User with id {id} not found.");

            var result = await _identityAuthService.RemoveRoleAsync(user, role, User.GetUserId());
            if (!result.Succeeded)
                return RoleChangeRejected(result);

            return Ok(await ToResponseAsync(user));
        }

        private ActionResult RoleChangeRejected(IdentityResult result) => Conflict(new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = "Role change rejected.",
            Detail = string.Join(" ", result.Errors.Select(e => e.Description))
        });

        private async Task<UserProfileResponse> ToResponseAsync(User user)
        {
            var response = _mapper.Map<UserProfileResponse>(user);
            response.Roles = (await _identityAuthService.GetRolesAsync(user)).ToList();
            return response;
        }

        private async Task<List<UserProfileResponse>> ToResponsesAsync(IEnumerable<User> users)
        {
            var responses = new List<UserProfileResponse>();
            foreach (var user in users)
                responses.Add(await ToResponseAsync(user));
            return responses;
        }
    }
}
