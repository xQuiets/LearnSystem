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

        public async Task<List<UserSystem>> GetAllUsersAsync()
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            return await context.UserSystems.OrderBy(u => u.IdUserSystem).ToListAsync();
        }

        public async Task<string?> CreateUserAsync(string login, string password, string firstName, string lastName, string role)
        {
            if (string.IsNullOrWhiteSpace(login) || login.Length < 3) return "Логин минимум 3 символа";
            if (string.IsNullOrWhiteSpace(password) || password.Length < 6) return "Пароль минимум 6 символов";

            using var context = await _contextFactory.CreateDbContextAsync();
            if (await context.UserSystems.AnyAsync(u => u.Login == login))
                return "Пользователь с таким логином уже существует";

            context.UserSystems.Add(new UserSystem
            {
                Login = login,
                PasswordHash = GetHash(password),
                FirstName = firstName,
                LastName = lastName,
                Role = role
            });
            await context.SaveChangesAsync();
            return null;
        }

        public async Task<bool> DeleteUserAsync(int idUserSystem)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var user = await context.UserSystems.FirstOrDefaultAsync(u => u.IdUserSystem == idUserSystem);
            if (user == null) return false;
            context.UserSystems.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> SetRoleAsync(int idUserSystem, string role)
        {
            using var context = await _contextFactory.CreateDbContextAsync();
            var user = await context.UserSystems.FirstOrDefaultAsync(u => u.IdUserSystem == idUserSystem);
            if (user == null) return false;
            user.Role = role;
            await context.SaveChangesAsync();
            return true;
        }
    }
}