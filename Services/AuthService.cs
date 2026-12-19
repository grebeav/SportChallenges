using SportChallenges.Data;
using SportChallenges.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Services
{
    public class AuthService
    {
        public (bool Success, string Message) Register(
            string username,
            string email,
            string password)
        {
            username = username.Trim();
            email = email.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                return (false, "Заполните все поля.");
            }

            if (password.Length < 6)
            {
                return (false, "Пароль должен содержать минимум 6 символов.");
            }

            using var db = new AppDbContext();

            if (db.Users.Any(u => u.Username == username))
                return (false, "Такой логин уже существует.");

            if (db.Users.Any(u => u.Email == email))
                return (false, "Такая электронная почта уже зарегистрирована.");

            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = PasswordHasher.HashPassword(password)
            };

            db.Users.Add(user);
            db.SaveChanges();

            return (true, "Регистрация успешно завершена!");
        }

        public (bool Success, string Message, User? User) Login(
            string username,
            string password)
        {
            using var db = new AppDbContext();

            var user = db.Users.FirstOrDefault(
                u => u.Username == username.Trim()
            );

            if (user == null ||
                !PasswordHasher.VerifyPassword(password, user.PasswordHash))
            {
                return (false, "Неверный логин или пароль.", null);
            }

            return (true, "Вход выполнен успешно!", user);
        }
    }
}
