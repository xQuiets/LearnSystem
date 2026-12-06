using System.Security.Cryptography;
using System.Text;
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

        // Тот же метод хеширования, что и в AuthService
        private string GetHash(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        // Метод регистрации. Возвращает текст ошибки или null, если успешно.
        public async Task<string?> RegisterUserAsync(string login, string password, string firstName, string lastName)
        {
            using var context = await _contextFactory.CreateDbContextAsync();

            // Проверяем, есть ли уже такой логин
            var existingUser = await context.UserSystems.FirstOrDefaultAsync(u => u.Login == login);
            if (existingUser != null)
            {
                return "Пользователь с таким логином уже существует";
            }

            // Создаем нового пользователя
            var newUser = new UserSystem
            {
                Login = login,
                PasswordHash = GetHash(password), // Хешируем пароль!
                FirstName = firstName,
                LastName = lastName,
                Role = "user" // По умолчанию всегда 'user'
            };

            context.UserSystems.Add(newUser);
            await context.SaveChangesAsync();

            return null; // Успешная регистрация
        }
    }
}