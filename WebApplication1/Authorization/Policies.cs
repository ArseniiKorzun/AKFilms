using System.Security.Claims;
using Cinema.Domain;

namespace WebApplication1.Authorization
{
    public static class Policies
    {
        public const string ManageMovies = "ManageMovies";
        public const string AdminOnly = "AdminOnly";
        public const string PublishMovies = "PublishMovies";
    }

    public static class ClaimsPrincipalExtensions
    {
        public static bool CanManageMovies(this ClaimsPrincipal user) =>
            user.IsInRole(Roles.Manager) || user.IsInRole(Roles.Admin);

        public static int? GetUserId(this ClaimsPrincipal user) =>
            int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;
    }
}
