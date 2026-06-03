// File: Services/StudentService.cs
// OOP Concepts: Association, ISearchable interface, Method Overloading,
//               Singleton usage, Append-only immutable audit log
using System;
using System.Collections.Generic;
using System.Linq;
namespace Project
{
    public class StudentService : ISearchable
    {
        private readonly List<Student>           _students;
        private readonly List<StudentHistoryLog> _historyLogs; // append-only, immutable

        public StudentService()
        {
            _students    = new List<Student>();
            _historyLogs = new List<StudentHistoryLog>();
        }

        // ── Real-time duplicate checks (called during field prompt) ──
        public bool IsEmailTaken(string email, string? excludeId = null)
        {
            email = email.Trim().ToLower();
            return _students.Any(s =>
                s.Email == email &&
                (excludeId == null || s.StudentId != excludeId));
        }

        public bool IsPhoneTaken(string phone, string? excludeId = null)
        {
            phone = phone.Trim();
            return _students.Any(s =>
                s.Phone == phone &&
                (excludeId == null || s.StudentId != excludeId));
        }

        // ── Registration ─────────────────────────────────────────
        public Student AddStudent(string name, string dobString, string email,
            string phone, string street, string city, string state,
            string pinCode, string addedBy)
        {
            string   vName  = Validator.ValidateName(name);
            DateTime vDob   = Validator.ValidateDateOfBirth(dobString);
            string   vEmail = Validator.ValidateEmail(email);
            string   vPhone = Validator.ValidatePhone(phone);

            // Final uniqueness guard (defence-in-depth — UI already checks live)
            if (IsEmailTaken(vEmail))
                throw new DuplicateRecordException($"Email already exists: {vEmail}");
            if (IsPhoneTaken(vPhone))
                throw new DuplicateRecordException($"Phone number already exists: {vPhone}");

            Validator.ValidateNotEmpty(street, "Street");
            Validator.ValidateNotEmpty(city,   "City");
            Validator.ValidateNotEmpty(state,  "State");
            string vPin = Validator.ValidatePinCode(pinCode);

            // Anonymous object — preview before save (OOP concept)
            var preview = new { Name = vName, Email = vEmail, Phone = vPhone };
            _ = preview;

            var address = new Address(street.Trim(), city.Trim(), state.Trim(), vPin);
            var student = new Student(vName, vDob, vEmail, vPhone, address);

            _students.Add(student);
            AppendLog(student, addedBy, "Registration", "-", student.StudentId);
            return student;
        }

        // ── Profile Update — Name is non-editable (trainer requirement) ──
        public void UpdateStudentField(string studentId, string field, string newValue, string changedBy)
        {
            var student = GetById(studentId);
            UpdateFieldInternal(student, field, newValue, changedBy);
        }

        // Overload — update via Student object reference (Method Overloading)
        public void UpdateProfile(Student student, string field, string newValue, string changedBy)
        {
            var existing = GetById(student.StudentId);
            UpdateFieldInternal(existing, field, newValue, changedBy);
        }

        private void UpdateFieldInternal(Student student, string field, string newValue, string changedBy)
        {
            string oldValue;
            switch (field.ToLower())
            {
                // "name" intentionally absent — non-editable by design
                case "email":
                    string vEmail = Validator.ValidateEmail(newValue);
                    if (IsEmailTaken(vEmail, student.StudentId))
                        throw new DuplicateRecordException("Email already in use by another account.");
                    oldValue = student.Email;
                    student.SetEmail(vEmail);
                    break;
                case "phone":
                    string vPhone = Validator.ValidatePhone(newValue);
                    if (IsPhoneTaken(vPhone, student.StudentId))
                        throw new DuplicateRecordException("Phone number already in use by another account.");
                    oldValue = student.Phone;
                    student.SetPhone(vPhone);
                    break;
                case "dob":
                    oldValue = student.DateOfBirth.ToString("yyyy-MM-dd");
                    student.SetDateOfBirth(Validator.ValidateDateOfBirth(newValue));
                    break;
                case "street":
                    oldValue = student.Address.Street;
                    student.Address.Street = Validator.ValidateNotEmpty(newValue, "Street");
                    break;
                case "city":
                    oldValue = student.Address.City;
                    student.Address.City = Validator.ValidateNotEmpty(newValue, "City");
                    break;
                case "state":
                    oldValue = student.Address.State;
                    student.Address.State = Validator.ValidateNotEmpty(newValue, "State");
                    break;
                case "pincode":
                    oldValue = student.Address.PinCode;
                    student.Address.PinCode = Validator.ValidatePinCode(newValue);
                    break;
                default:
                    throw new ValidationException(
                        $"Field '{field}' cannot be updated. " +
                        "Editable fields: email, phone, dob, street, city, state, pincode. " +
                        "Note: Name is permanently fixed and cannot be changed.");
            }
            AppendLog(student, changedBy, field, oldValue, newValue);
        }

        // ── Account Control ───────────────────────────────────────
        public void DeactivateStudent(string studentId, string changedBy)
        {
            var student = GetById(studentId);
            if (!student.IsActive())
                throw new ValidationException("Account is already inactive. No change made.");
            student.Deactivate();
            AppendLog(student, changedBy, "Status", "Active", "Inactive");
        }

        public void ReactivateStudent(string studentId, string changedBy)
        {
            var student = GetById(studentId);
            if (student.IsActive())
                throw new ValidationException("Account is already active. No change made.");
            student.Activate();
            AppendLog(student, changedBy, "Status", "Inactive", "Active");
        }

        public void DeleteStudent(string studentId, string deletedBy)
        {
            var student = GetById(studentId);
            AppendLog(student, deletedBy, "Deletion", student.StudentId, "PERMANENTLY DELETED");
            _students.Remove(student);
        }

        // ── ISearchable ───────────────────────────────────────────
        public List<Student> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return new List<Student>();
            query = query.Trim();
            string lower = query.ToLower();
            return _students.Where(s =>
                s.StudentId.Equals(query, StringComparison.OrdinalIgnoreCase)
                || s.Name.ToLower().Contains(lower)
                || s.Email.ToLower().Contains(lower)
                || s.Phone.Contains(query)
            ).ToList();
        }

        // Overload — partial name search (Method Overloading)
        public List<Student> Search(string name, bool isPartial)
        {
            if (!isPartial)
                return _students.Where(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)).ToList();
            return _students.Where(s => s.Name.ToLower().Contains(name.ToLower())).ToList();
        }

        public List<Student> GetAll() => new List<Student>(_students);

        public Student GetById(string id)
        {
            var student = _students.FirstOrDefault(s =>
                s.StudentId.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (student == null)
                throw new RecordNotFoundException($"No student found with ID '{id}'.");
            return student;
        }

        // Overload — with optional history (Method Overloading)
        public string GetStudentInfo(string id, bool includeHistory)
        {
            var student = GetById(id);
            if (includeHistory) ViewHistory(id);
            return student.GetDetails();
        }
        public string GetStudentInfo(bool includeHistory, string id) =>
            GetStudentInfo(id, includeHistory);

        // ── History for display (console) ─────────────────────────
        public void ViewHistory(string studentId)
        {
            var logs = GetHistoryForStudent(studentId);
            if (!logs.Any())
            {
                Console.WriteLine($"\n  No history found for Student ID: {studentId}.\n");
                return;
            }
            string sep = new string('-', 102);
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {sep}");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"  AUDIT HISTORY for {studentId}  ({logs.Count} entries | newest first | read-only)");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {sep}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"  {"#",-4} {"TIMESTAMP",-22} {"FIELD",-16} {"OLD VALUE",-26} {"NEW VALUE",-26} CHANGED BY");
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {sep}");
            Console.ResetColor();
            for (int i = 0; i < logs.Count; i++)
            {
                var log = logs[i];
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"  {(i + 1),-4} {log.Timestamp:yyyy-MM-dd HH:mm:ss}  ");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write($"{log.FieldChanged,-16} ");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write($"{log.OldValue,-26} ");
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Write($"{log.NewValue,-26} ");
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine(log.ChangedBy);
                Console.ResetColor();
            }
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"  {sep}");
            Console.ResetColor();
            Console.WriteLine($"  Audit logs are immutable. No edit or delete permitted.\n");
        }

        // ── History for report generation ─────────────────────────
        public List<StudentHistoryLog> GetHistoryForStudent(string studentId)
        {
            return _historyLogs
                .Where(l => l.StudentId == studentId)
                .OrderByDescending(l => l.Timestamp)
                .ToList();
        }

        // ── Pagination ────────────────────────────────────────────
        public List<Student> GetPage(int pageNumber, SortField sort = SortField.Id)
        {
            const int pageSize = 10;
            var sorted = sort == SortField.Name
                ? _students.OrderBy(s => s.Name).ToList()
                : _students.OrderBy(s => s.StudentId).ToList();
            return sorted.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        }

        public int TotalPages    => _students.Count == 0 ? 1 : (int)Math.Ceiling(_students.Count / 10.0);
        public int TotalStudents => _students.Count;

        private void AppendLog(Student student, string changedBy,
            string field, string oldVal, string newVal) =>
            _historyLogs.Add(new StudentHistoryLog(student, changedBy, field, oldVal, newVal));
    }
}
