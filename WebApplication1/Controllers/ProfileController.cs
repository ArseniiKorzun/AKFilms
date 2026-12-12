using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Authorization;
using WebApplication1.Contracts;
using Cinema.Business.Services;
using Cinema.Domain.Entities;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController(
        IdentityAuthService _identityAuthService,
        IValidator<ChangePasswordRequest> _changePasswordValidator,
        IValidator<UpdateProfileRequest> _updateProfileValidator,
        IMapper _mapper) : ControllerBase
    {
        [HttpGet("GetUser")]
        public async Task<ActionResult<UserProfileResponse>> GetUser()
        {
            var user = await CurrentUserAsync();
            if (user == null)
                return Unauthorized();

            return Ok(await ToResponseAsync(user));
        }

        [HttpPut("Settings")]
        public async Task<ActionResult<UserProfileResponse>> UpdateSettings([FromBody] UpdateProfileRequest request)
        {
            var validationResult = _updateProfileValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var user = await CurrentUserAsync();
            if (user == null)
                return Unauthorized();

            _mapper.Map(request, user);
            var result = await _identityAuthService.UpdateProfileAsync(user);
            if (!result.Succeeded)
                return ValidationProblem(new ValidationProblemDetails(result.Errors.ToDictionary(e => e.Code, e => new[] { e.Description })));

            return Ok(await ToResponseAsync(user));
        }

        [HttpPost("ChangePassword")]
        public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var validationResult = _changePasswordValidator.Validate(request);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            var user = await CurrentUserAsync();
            if (user == null)
                return Unauthorized();

            var result = await _identityAuthService.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
                return ValidationProblem(new ValidationProblemDetails(result.Errors
                    .GroupBy(e => e.Code)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray())));

            return NoContent();
        }

        private async Task<User> CurrentUserAsync()
        {
            var id = User.GetUserId();
            return id == null ? null : await _identityAuthService.GetProfileAsync(id.Value);
        }

        private async Task<UserProfileResponse> ToResponseAsync(User user)
        {
            var response = _mapper.Map<UserProfileResponse>(user);
            response.Roles = (await _identityAuthService.GetRolesAsync(user)).ToList();
            return response;
        }
    }
}
