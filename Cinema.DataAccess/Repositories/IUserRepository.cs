using System.Security.Claims;
using Cinema.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Cinema.DataAccess.Repositories
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllAsync();
        Task<List<User>> SearchAsync(string query);
        Task<User> FindByIdAsync(int id);
        Task<User> FindByEmailAsync(string email);
        Task<User> FindByNameAsync(string userName);
        Task<IdentityResult> CreateAsync(User user, string password);
        Task<bool> CheckPasswordAsync(User user, string password);
        Task<IList<string>> GetRolesAsync(User user);
        Task<IdentityResult> AddToRoleAsync(User user, string role);
        Task<IdentityResult> RemoveFromRoleAsync(User user, string role);
        Task EnsureRoleAsync(string role);
        Task<IdentityResult> ChangePasswordAsync(User user, string currentPassword, string newPassword);
        Task<IdentityResult> UpdateAsync(User user);
        Task<IList<Claim>> GetClaimsAsync(User user);
        Task<IdentityResult> AddClaimAsync(User user, Claim claim);
    }
}
