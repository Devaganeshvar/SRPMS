// File: Utilities/Validator.cs
// OOP Concepts: Static class, Method Overloading, Encapsulation
using System;
using System.Text.RegularExpressions;
namespace Project
{
    public static class Validator
    {
        public static string ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Name cannot be empty.");
            name = name.Trim();
            if (name.Length < 2 || name.Length > 50)
                throw new ValidationException("Name must be 2-50 characters long.");
            if (!Regex.IsMatch(name, @"^[a-zA-Z ]+$"))
                throw new ValidationException("Name must contain letters and spaces only.");
            return name;
        }

        // Strict email validation:
        //   - Must have exactly one @
        //   - Local part: letters, digits, dots, hyphens, underscores
        //   - Domain: letters, digits, hyphens
        //   - TLD: 2-6 letters only (rejects gmailo.com, test.c, etc.)
        public static string ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException("Email cannot be empty.");
            email = email.Trim().ToLower();
            // Strict regex: TLD must be 2-6 alpha characters
            if (!Regex.IsMatch(email, @"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,6}$"))
                throw new ValidationException("Invalid email format (e.g. name@gmail.com). Ensure domain and extension are correct.");
            // Extra: reject if domain part has invalid consecutive dots
            var parts = email.Split('@');
            if (parts.Length != 2 || parts[1].Contains("..") || parts[1].StartsWith(".") || parts[1].EndsWith("."))
                throw new ValidationException("Invalid email domain. Example: name@gmail.com");
            return email;
        }

        public static string ValidatePhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new ValidationException("Phone number cannot be empty.");
            phone = phone.Trim();
            if (!Regex.IsMatch(phone, @"^\d{10}$"))
                throw new ValidationException("Phone must be exactly 10 digits (numbers only, no spaces or symbols).");
            return phone;
        }

        public static DateTime ValidateDateOfBirth(string dobString)
        {
            if (!DateTime.TryParseExact(dobString, "yyyy-MM-dd",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out DateTime dob))
                throw new ValidationException("Date of Birth must be in YYYY-MM-DD format (e.g. 2003-08-15).");
            if (dob > DateTime.Today)
                throw new ValidationException("Date of Birth cannot be a future date.");
            int age = DateTime.Today.Year - dob.Year;
            if (dob.Date > DateTime.Today.AddYears(-age)) age--;
            if (age < 15)
                throw new ValidationException("Student must be at least 15 years old.");
            return dob;
        }

        public static string ValidatePinCode(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin))
                throw new ValidationException("Pin Code cannot be empty.");
            pin = pin.Trim();
            if (!Regex.IsMatch(pin, @"^\d{6}$"))
                throw new ValidationException("Pin Code must be exactly 6 digits.");
            return pin;
        }

        public static void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException("Password cannot be empty.");
            if (password.Length < 8)
                throw new ValidationException("Password must be at least 8 characters long.");
            if (!Regex.IsMatch(password, @"\d"))
                throw new ValidationException("Password must contain at least one digit (0-9).");
            if (!Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]"))
                throw new ValidationException("Password must contain at least one special character (@, #, $, ! etc.).");
        }

        public static string ValidateNotEmpty(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationException($"{fieldName} cannot be empty.");
            return value.Trim();
        }

        // Overload - with min length (Method Overloading)
        public static string ValidateNotEmpty(string value, string fieldName, int minLen)
        {
            value = ValidateNotEmpty(value, fieldName);
            if (value.Length < minLen)
                throw new ValidationException($"{fieldName} must be at least {minLen} characters.");
            return value;
        }

        // Overload - with regex pattern (Method Overloading)
        public static string ValidatePattern(string value, string fieldName, string pattern, string hint)
        {
            value = ValidateNotEmpty(value, fieldName);
            if (!Regex.IsMatch(value, pattern))
                throw new ValidationException($"Invalid {fieldName}: {hint}");
            return value;
        }
    }
}
