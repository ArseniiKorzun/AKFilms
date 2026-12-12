using System.Security.Claims;
using Cinema.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cinema.DataAccess.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;

        public UserRepository(UserManager<User> userManager, RoleManager<IdentityRole<int>> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        public Task<List<User>> GetAllAsync() => _userManager.Users.ToListAsync();

        public Task<List<User>> SearchAsync(string query)
        {
            var normalized = query.ToUpperInvariant();
            return _userManager.Users
                .Where(u => u.NormalizedUserName.Contains(normalized) || u.NormalizedEmail.Contains(normalized))
                .ToListAsync();
        }

        public Task<IdentityResult> RemoveFromRoleAsync(User user, string role) => _userManager.RemoveFromRoleAsync(user, role);

        public Task<User> FindByIdAsync(int id) => _userManager.FindByIdAsync(id.ToString());

        public Task<User> FindByEmailAsync(string email) => _userManager.FindByEmailAsync(email);

        public Task<User> FindByNameAsync(string userName) => _userManager.FindByNameAsync(userName);

        public Task<IdentityResult> CreateAsync(User user, string password) => _userManager.CreateAsync(user, password);

        public Task<bool> CheckPasswordAsync(User user, string password) => _userManager.CheckPasswordAsync(user, password);

        public Task<IList<string>> GetRolesAsync(User user) => _userManager.GetRolesAsync(user);

        public Task<IdentityResult> AddToRoleAsync(User user, string role) => _userManager.AddToRoleAsync(user, role);

        public Task<IdentityResult> ChangePasswordAsync(User user, string currentPassword, string newPassword) =>
            _userManager.ChangePasswordAsync(user, currentPassword, newPassword);

        public Task<IdentityResult> UpdateAsync(User user) => _userManager.UpdateAsync(user);

        public Task<IList<Claim>> GetClaimsAsync(User user) => _userManager.GetClaimsAsync(user);

        public Task<IdentityResult> AddClaimAsync(User user, Claim claim) => _userManager.AddClaimAsync(user, claim);

        public async Task EnsureRoleAsync(string role)
        {
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole<int>(role));
        }
    }
}
