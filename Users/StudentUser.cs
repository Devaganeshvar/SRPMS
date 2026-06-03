// File: Users/StudentUser.cs
// OOP Concepts: Single Inheritance, Multiple Interface Implementation,
//               Method Overriding (Polymorphism)
using System;
namespace Project
{
    public class StudentUser : BaseUser, IUserProfile
    {
        private Student  _studentRef;
        private DateTime _lastLogin;
        private bool     _hasChangedPassword;
        private readonly StudentService _studentService;

        public Student  StudentRef         => _studentRef;
        public DateTime LastLogin          => _lastLogin;
        public bool     HasChangedPassword => _hasChangedPassword;

        public StudentUser(Student studentRef, string password, StudentService service)
            : base(studentRef.Email, password, UserRole.Student)
        {
            _studentRef         = studentRef;
            _lastLogin          = DateTime.MinValue;
            _hasChangedPassword = false;
            _studentService     = service;
        }

        // Override — Polymorphism (different output per runtime type)
        // Fixed layout: all fields visible including full address with pincode
        public override string GetProfileSummary()
        {
            const int W = 60;   // inner content width (between borders)
            string top   = new string('═', W);
            string mid   = new string('─', W);
            string blank = $"  ║ {" ".PadRight(W)} ║";

            string status   = _studentRef.IsActive() ? "ACTIVE" : "INACTIVE [Login Blocked]";
            string loginStr = _lastLogin == DateTime.MinValue
                ? "Never"
                : _lastLogin.ToString("yyyy-MM-dd HH:mm");
            string pwdStatus = _hasChangedPassword
                ? "Changed by student"
                : "Set by admin  (! Change required)";

            // Address split into components for full visibility
            var addr = _studentRef.Address;

            string Row(string label, string value, bool editable = false)
            {
                string editTag = editable ? " [editable]" : " [read-only]";
                string val     = value.Length > (W - label.Length - 14)
                    ? value[..(W - label.Length - 14)]
                    : value;
                string content = $"{label,-14} {val}";
                // Pad to exact width
                int pad = W - content.Length;
                if (pad < 0) pad = 0;
                return $"  ║ {content}{" ".PadRight(pad)} ║";
            }

            return
                $"\n  ╔{top}╗\n" +
                $"  ║ {"  STUDENT PROFILE".PadRight(W)} ║\n" +
                $"  ╠{top}╣\n" +
                $"  ║ {"  PERSONAL INFORMATION".PadRight(W)} ║\n" +
                $"  ╠{mid}╣\n" +
                Row("Student ID :", _studentRef.StudentId) + "\n" +
                Row("Full Name  :", _studentRef.Name) + "\n" +
                Row("Date of Birth:", $"{_studentRef.DateOfBirth:yyyy-MM-dd}  (Age: {_studentRef.Age})") + "\n" +
                Row("Email      :", _studentRef.Email, editable: true) + "\n" +
                Row("Phone      :", _studentRef.Phone, editable: true) + "\n" +
                Row("Status     :", status) + "\n" +
                Row("Registered :", _studentRef.RegistrationDate.ToString("yyyy-MM-dd")) + "\n" +
                Row("Last Login :", loginStr) + "\n" +
                Row("Username   :", Username) + "\n" +
                Row("Password   :", pwdStatus) + "\n" +
                $"  ╠{mid}╣\n" +
                $"  ║ {"  ADDRESS".PadRight(W)} ║\n" +
                $"  ╠{mid}╣\n" +
                Row("Street     :", addr.Street) + "\n" +
                Row("City       :", addr.City) + "\n" +
                Row("State      :", addr.State) + "\n" +
                Row("Pin Code   :", addr.PinCode) + "\n" +
                $"  ╠{mid}╣\n" +
                $"  ║ {"  [read-only] = cannot be changed".PadRight(W)} ║\n" +
                $"  ║ {"  [editable]  = use 'Update My Contact Info'".PadRight(W)} ║\n" +
                $"  ╚{top}╝\n";
        }

        public override bool CanEdit(string field)
        {
            string f = field.ToLower();
            return f == "email" || f == "phone";
        }

        public void RecordLogin() => _lastLogin = DateTime.Now;

        public void ViewProfile() => Console.WriteLine(GetProfileSummary());

        public void UpdateContactInfo(string newEmail, string newPhone)
        {
            if (!string.IsNullOrWhiteSpace(newEmail))
                _studentService.UpdateStudentField(_studentRef.StudentId, "email", newEmail, Username);
            if (!string.IsNullOrWhiteSpace(newPhone))
                _studentService.UpdateStudentField(_studentRef.StudentId, "phone", newPhone, Username);
            _studentRef = _studentService.GetById(_studentRef.StudentId);
            UI.Toast("Contact information updated successfully.", ToastType.Success);
        }

        public void ChangePassword(string oldPassword, string newPassword)
        {
            ChangePasswordInternal(oldPassword, newPassword);
            _hasChangedPassword = true;
            UI.Toast("Password changed successfully.", ToastType.Success);
        }

        public void ViewHistory() => _studentService.ViewHistory(_studentRef.StudentId);
    }
}
