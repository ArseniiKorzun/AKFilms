using Cinema.DataAccess.Repositories;
using Cinema.Domain;
using Cinema.Domain.Entities;
using System.Security.Claims;

namespace Cinema.Business.Services
{
    public record SeedAccount(string Email, string Password, string Role, string DisplayName);

    public class IdentitySeeder(IUserRepository _userRepository)
    {
        public async Task SeedAsync(IEnumerable<SeedAccount> accounts)
        {
            foreach (var role in new[] { Roles.Admin, Roles.Manager, Roles.User })
                await _userRepository.EnsureRoleAsync(role);

            foreach (var account in accounts)
                await EnsureAccountAsync(account);
        }

        private async Task EnsureAccountAsync(SeedAccount account)
        {
            var user = await _userRepository.FindByEmailAsync(account.Email);
            if (user == null)
            {
                user = new User { Email = account.Email, UserName = account.Email, DisplayName = account.DisplayName, CreatedAt = DateTime.UtcNow };
                var result = await _userRepository.CreateAsync(user, account.Password);
                if (!result.Succeeded)
                    throw new InvalidOperationException("Seed account could not be created: " + string.Join(" ", result.Errors.Select(e => e.Description)));
            }

            if (!(await _userRepository.GetRolesAsync(user)).Contains(account.Role))
                await _userRepository.AddToRoleAsync(user, account.Role);

            if (account.Role is Roles.Admin or Roles.Manager &&
                !(await _userRepository.GetClaimsAsync(user)).Any(c => c.Type == Permissions.ClaimType && c.Value == Permissions.MoviesPublish))
                await _userRepository.AddClaimAsync(user, new Claim(Permissions.ClaimType, Permissions.MoviesPublish));
        }
    }
}
