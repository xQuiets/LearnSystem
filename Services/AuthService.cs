using System.Security.Cryptography;
using System.Text;
using LearnSystem.Data;
using LearnSystem.Models;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;

namespace LearnSystem.Services
{
    public class AuthService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ProtectedLocalStorage _localStorage;

        public AuthService(IDbContextFactory<AppDbContext> contextFactory, ProtectedLocalStorage localStorage)
        {
            _contextFactory = contextFactory;
            _localStorage = localStorage;
        }

        public string GetHash(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        public async Task<UserSystem?> AuthenticateAsync(string login, string password)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var hash = GetHash(password);

            var user = await context.UserSystems
                .FirstOrDefaultAsync(u => u.Login == login && u.PasswordHash == hash);

            if (user != null)
            {
                await _localStorage.SetAsync("CurrentUser", user);
                return user;
            }
            return null;
        }
        public async Task<UserSystem?> GetCurrentUserAsync()
        {
            var result = await _localStorage.GetAsync<UserSystem>("CurrentUser");
            return result.Success ? result.Value : null;
        }

        public async Task LogoutAsync()
        {
            await _localStorage.DeleteAsync("CurrentUser");
        }
    }
}