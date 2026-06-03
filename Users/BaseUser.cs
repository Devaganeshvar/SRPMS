// File: Users/BaseUser.cs
// OOP Concepts: Abstract Class, Encapsulation, SHA-256 password hashing
using System;
using System.Security.Cryptography;
using System.Text;
namespace Project
{
    public abstract class BaseUser
    {
        private string _username;
        private string _passwordHash;
        protected UserRole Role { get; set; }

        public string Username => _username;

        protected BaseUser(string username, string rawPassword, UserRole role)
        {
            _username     = ValidateUsername(username);
            Validator.ValidatePassword(rawPassword);
            _passwordHash = HashPassword(rawPassword);
            Role          = role;
        }

        // Abstract methods — each subclass produces different output (Polymorphism)
        public abstract string GetProfileSummary();
        public abstract bool   CanEdit(string field);

        private int _failedLoginAttempts = 0;

        public bool Login(string enteredPassword)
        {
            bool success = _passwordHash == HashPassword(enteredPassword);

            if (success)
            {
                _failedLoginAttempts = 0;
            }
            else
            {
                _failedLoginAttempts++;
            }

            return success;
        }

        public int GetFailedLoginAttempts()
        {
            return _failedLoginAttempts;
        }

        public void Logout() =>
            UI.Toast($"{_username} logged out.", ToastType.Success);

        public void ChangePasswordInternal(string oldPassword, string newPassword)
        {
            if (_passwordHash != HashPassword(oldPassword))
                throw new AuthenticationException("Incorrect current password.");
            if (HashPassword(oldPassword) == HashPassword(newPassword))
                throw new ValidationException("New password must differ from the current password.");
            Validator.ValidatePassword(newPassword);
            _passwordHash = HashPassword(newPassword);
        }

        public void ResetPasswordInternal(string newPassword)
        {
            Validator.ValidatePassword(newPassword);
            _passwordHash = HashPassword(newPassword);
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private static string ValidateUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ValidationException("Username cannot be empty.");
            return username.Trim().ToLower();
        }
    }
}
