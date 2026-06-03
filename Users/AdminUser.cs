// File: Users/AdminUser.cs
// OOP Concepts: Single Inheritance, Multiple Interface Implementation,
//               Sealed Override, Method Overriding, base keyword
using System;
using System.Collections.Generic;
namespace Project
{
    public class AdminUser : BaseUser, IUserProfile
    {
        private string _adminId;
        private string _fullName;
        private string _email;
        private readonly StudentService _studentService;

        public string AdminId    => _adminId;
        public string FullName   => _fullName;
        public string AdminEmail => _email;

        public AdminUser(string adminId, string fullName, string email,
                         string username, string password, StudentService service)
            : base(username, password, UserRole.Admin)
        {
            _adminId        = adminId;
            _fullName       = Validator.ValidateName(fullName);
            _email          = Validator.ValidateEmail(email);
            _studentService = service;
        }

        // Sealed override — Polymorphism: different output than StudentUser
        public sealed override string GetProfileSummary()
        {
            const int W = 50;
            string top = new string('═', W);
            string mid = new string('-', W);

            string Row(string label, string value)
            {
                string content = $"  {label,-14} {value}";
                int pad = (W + 2) - content.Length;
                return $"  ║{content}{" ".PadRight(pad > 0 ? pad : 0)}║";
            }

            return
                $"\n  ╔{top}╗\n" +
                $"  ║{"  ADMINISTRATOR PROFILE".PadRight(W + 2)}║\n" +
                $"  ╠{top}╣\n" +
                Row("Admin ID   :", _adminId) + "\n" +
                Row("Full Name  :", _fullName) + "\n" +
                Row("Email      :", _email) + "\n" +
                Row("Username   :", Username) + "\n" +
                Row("Role       :", Role.ToString()) + "\n" +
                $"  ╚{top}╝\n";
        }

        // Admin can edit any field except name
        public override bool CanEdit(string field) => field.ToLower() != "name";

        public void ViewProfile() => Console.WriteLine(GetProfileSummary());

        public void UpdateContactInfo(string newEmail, string newPhone)
        {
            _email = Validator.ValidateEmail(newEmail);
            UI.Toast("Admin email updated.", ToastType.Success);
        }

        public void ChangePassword(string oldPassword, string newPassword)
        {
            ChangePasswordInternal(oldPassword, newPassword);
            UI.Toast("Password changed successfully.", ToastType.Success);
        }

        public Student RegisterStudent(string name, string dob, string email,
            string phone, string street, string city, string state, string pin) =>
            _studentService.AddStudent(name, dob, email, phone, street, city, state, pin, Username);

        public void UpdateStudentProfile(string id, string field, string val) =>
            _studentService.UpdateStudentField(id, field, val, Username);

        public void DeleteStudent(string id) => _studentService.DeleteStudent(id, Username);

        public List<Student> ViewAllStudents() => _studentService.GetAll();
        public List<Student> SearchStudents(string q) => _studentService.Search(q);
        public void DeactivateStudent(string id) => _studentService.DeactivateStudent(id, Username);
        public void ReactivateStudent(string id)  => _studentService.ReactivateStudent(id, Username);
        public void ViewStudentHistory(string id) => _studentService.ViewHistory(id);
        public List<Student> GetPage(int page, SortField sort) => _studentService.GetPage(page, sort);
        public int TotalPages    => _studentService.TotalPages;
        public int TotalStudents => _studentService.TotalStudents;
    }
}
