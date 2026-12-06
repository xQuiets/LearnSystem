using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using LearnSystem.Data;
using LearnSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnSystem.Services
{
    public class RegisterService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public RegisterService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        private string GetHash(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        public async Task<string?> RegisterUserAsync(string login, string password, string firstName, string lastName)
        {
            if (login.Length < 3)
                return "Логин должен содержать минимум 3 символа";

            if (password.Length < 6)
                return "Пароль должен содержать минимум 6 символов";

            if (!Regex.IsMatch(firstName, @"^[a-zA-Zа-яА-Я\s\-]+$"))
                return "Имя должно содержать только буквы";

            if (!Regex.IsMatch(lastName, @"^[a-zA-Zа-яА-Я\s\-]+$"))
                return "Фамилия должна содержать только буквы";

            using var context = await _contextFactory.CreateDbContextAsync();

            var existingUser = await context.UserSystems.FirstOrDefaultAsync(u => u.Login == login);
            if (existingUser != null)
            {
                return "Пользователь с таким логином уже существует";
            }

            var newUser = new UserSystem
            {
                Login = login,
                PasswordHash = GetHash(password),
                FirstName = firstName,
                LastName = lastName,
                Role = "user"
            };

            context.UserSystems.Add(newUser);
            await context.SaveChangesAsync();

            return null;
        }
    }
}