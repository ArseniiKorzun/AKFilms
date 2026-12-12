using Cinema.Business.Dtos;
using Cinema.DataAccess.Repositories;
using Cinema.Domain;
using Cinema.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

namespace Cinema.Business.Services
{
    public class IdentityAuthService(IUserRepository _userRepository)
    {
        public Task<List<User>> GetAllAsync() => _userRepository.GetAllAsync();

        public Task<List<User>> SearchAsync(string query) => _userRepository.SearchAsync(query);

        public Task<IdentityResult> AddRoleAsync(User user, string role) => _userRepository.AddToRoleAsync(user, role);

        public async Task<IdentityResult> RemoveRoleAsync(User target, string role, int? actorId)
        {
            if (role == Roles.Admin && target.Id == actorId)
                return IdentityResult.Failed(new IdentityError { Code = "SelfAdminRemoval", Description = "You cannot remove the Admin role from your own account." });
            return await _userRepository.RemoveFromRoleAsync(target, role);
        }

        public Task<User> GetProfileAsync(int id) => _userRepository.FindByIdAsync(id);

        public Task<IdentityResult> ChangePasswordAsync(User user, string currentPassword, string newPassword) =>
            _userRepository.ChangePasswordAsync(user, currentPassword, newPassword);

        public Task<IdentityResult> UpdateProfileAsync(User user) => _userRepository.UpdateAsync(user);

        public async Task<bool> LoginExistsAsync(string login) => await _userRepository.FindByNameAsync(login) != null;

        public async Task<bool> EmailExistsAsync(string email) => await _userRepository.FindByEmailAsync(email) != null;

        public async Task<IdentityResult> RegisterAsync(User user, string password)
        {
            var result = await _userRepository.CreateAsync(user, password);
            if (result.Succeeded)
                await _userRepository.AddToRoleAsync(user, Roles.User);
            return result;
        }

        public Task<IList<string>> GetRolesAsync(User user) => _userRepository.GetRolesAsync(user);

        public async Task<IList<Claim>> GetPermissionClaimsAsync(User user) =>
            (await _userRepository.GetClaimsAsync(user)).Where(c => c.Type == Permissions.ClaimType).ToList();

        public async Task<User> ValidateUserAsync(string loginOrEmail, string password)
        {
            var user = await _userRepository.FindByEmailAsync(loginOrEmail) ?? await _userRepository.FindByNameAsync(loginOrEmail);
            return user != null && await _userRepository.CheckPasswordAsync(user, password) ? user : null;
        }

        public async Task<bool> ValidateUserCredentialsAsync(LoginDto loginDto)
        {
            var user = await _userRepository.FindByNameAsync(loginDto.Login) ?? await _userRepository.FindByEmailAsync(loginDto.Login);
            if (user == null)
                return false;
            return await _userRepository.CheckPasswordAsync(user, loginDto.Password);
        }
    }
}
