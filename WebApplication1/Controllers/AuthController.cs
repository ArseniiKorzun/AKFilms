using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Contracts;
using Cinema.Domain.Entities;
using Cinema.Business.Dtos;
using Cinema.Business.Services;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(
        IdentityAuthService _identityAuthService,
        IValidator<IdentityRegisterRequest> _registerValidator,
        IValidator<IdentityLoginRequest> _loginValidator,
        IMapper _mapper,
        JwtTokenService _jwtTokenService,
        RefreshTokenService _refreshTokenService) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<ActionResult<UserProfileResponse>> Register([FromBody] IdentityRegisterRequest data)
        {
            var validationResult = _registerValidator.Validate(data);
            if (!validationResult.IsValid)
                return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));

            if (await _identityAuthService.LoginExistsAsync(data.Login))
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Login is already taken.",
                    Detail = $"Login '{data.Login}' is already taken. Choose another login."
                });

            if (await _identityAuthService.EmailExistsAsync(data.Email))
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Email is already registered.",
                    Detail = "User with this email already exists."
                });

            var user = _mapper.Map<User>(data);
            var result = await _identityAuthService.RegisterAsync(user, data.Password);
            if (!result.Succeeded)
                return IdentityFailure(result);

            var response = _mapper.Map<UserProfileResponse>(user);
            response.Roles = [Cinema.Domain.Roles.User];
            return CreatedAtAction("GetById", "AdminUsers", new { id = user.Id }, response);
        }

        [HttpPost("token")]
        public async Task<ActionResult<TokenResponse>> CreateToken([FromBody] TokenRequest data, [FromServices] IValidator<TokenRequest> _tokenValidator)
        {
            var validationResult = _tokenValidator.Validate(data);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var user = await _identityAuthService.ValidateUserAsync(data.Login, data.Password);
            if (user == null)
                return Unauthorized(new ProblemDetails
                {
                    Status = StatusCodes.Status401Unauthorized,
                    Title = "Login failed.",
                    Detail = "Invalid login or password."
                });

            return Ok(await BuildTokenResponseAsync(user, await _refreshTokenService.IssueAsync(user)));
        }

        [HttpPost("refresh")]
        public async Task<ActionResult<TokenResponse>> Refresh([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> _refreshValidator)
        {
            var validationResult = _refreshValidator.Validate(data);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var rotated = await _refreshTokenService.RotateAsync(data.RefreshToken);
            if (rotated == null)
                return InvalidRefreshToken();

            return Ok(await BuildTokenResponseAsync(rotated.User, rotated.Refresh));
        }

        [HttpPost("logout")]
        public async Task<ActionResult> Logout([FromBody] RefreshTokenRequest data, [FromServices] IValidator<RefreshTokenRequest> _refreshValidator)
        {
            var validationResult = _refreshValidator.Validate(data);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            if (!await _refreshTokenService.RevokeSessionAsync(data.RefreshToken))
                return InvalidRefreshToken();

            return NoContent();
        }

        private async Task<TokenResponse> BuildTokenResponseAsync(Cinema.Domain.Entities.User user, IssuedRefreshToken refresh)
        {
            var roles = await _identityAuthService.GetRolesAsync(user);
            var permissions = await _identityAuthService.GetPermissionClaimsAsync(user);
            var (token, expiresAt) = _jwtTokenService.Create(user, roles, permissions);
            return new TokenResponse
            {
                Token = token,
                ExpiresAt = expiresAt,
                RefreshToken = refresh.Token,
                RefreshTokenExpiresAt = refresh.ExpiresAt,
                SessionId = refresh.SessionId,
            };
        }

        private ActionResult InvalidRefreshToken() => Unauthorized(new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = "Invalid refresh token.",
            Detail = "Refresh token is invalid, expired, or its session was closed."
        });

        [HttpPost("login")]
        public async Task<ActionResult<bool>> Login([FromBody] IdentityLoginRequest data)
        {
            var validationResult = _loginValidator.Validate(data);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors);

            var loginDto = _mapper.Map<LoginDto>(data);
            var isValid = await _identityAuthService.ValidateUserCredentialsAsync(loginDto);
            return Ok(isValid);
        }

        private ActionResult IdentityFailure(IdentityResult result)
        {
            var errors = result.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());

            if (result.Errors.Any(e => e.Code is "DuplicateUserName" or "DuplicateEmail"))
                return Conflict(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Registration conflict.",
                    Detail = string.Join(" ", result.Errors.Select(e => e.Description))
                });

            return ValidationProblem(new ValidationProblemDetails(errors));
        }
    }
}
