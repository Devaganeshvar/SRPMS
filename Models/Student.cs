// File: Models/Student.cs
// OOP Concepts: Encapsulation, Constructor Overloading (Default / Parameterized / Copy),
//               Composition (Address), Properties with private backing fields
using System;
namespace Project
{
    public class Student
    {
        // ── Private backing fields (Encapsulation) ──────────────
        private string        _studentId;
        private string        _name;
        private DateTime      _dateOfBirth;
        private string        _email;
        private string        _phone;
        private Address       _address;
        private StudentStatus _status;
        private DateTime      _registrationDate;

        // ── Read-only properties ─────────────────────────────────
        public string        StudentId        => _studentId;
        public string        Name             => _name;
        public DateTime      DateOfBirth      => _dateOfBirth;
        public string        Email            => _email;
        public string        Phone            => _phone;
        public Address       Address          => _address;
        public StudentStatus Status           => _status;
        public DateTime      RegistrationDate => _registrationDate;

        public int Age
        {
            get
            {
                int a = DateTime.Today.Year - _dateOfBirth.Year;
                if (_dateOfBirth.Date > DateTime.Today.AddYears(-a)) a--;
                return a;
            }
        }

        // ── Default Constructor ──────────────────────────────────
        public Student()
        {
            _studentId        = "";
            _name             = "";
            _dateOfBirth      = DateTime.Today.AddYears(-15);
            _email            = "";
            _phone            = "";
            _address          = new Address();
            _status           = StudentStatus.Active;
            _registrationDate = DateTime.Now;
        }

        // ── Parameterized Constructor (without address) ──────────
        public Student(string name, DateTime dob, string email, string phone)
        {
            _studentId        = StudentIDGenerator.GetInstance().GenerateId();
            _name             = name;
            _dateOfBirth      = dob;
            _email            = email;
            _phone            = phone;
            _address          = new Address();
            _status           = StudentStatus.Active;
            _registrationDate = DateTime.Now;
        }

        // ── Parameterized Constructor (with address) ─────────────
        public Student(string name, DateTime dob, string email, string phone, Address address)
        {
            _studentId        = StudentIDGenerator.GetInstance().GenerateId();
            _name             = name;
            _dateOfBirth      = dob;
            _email            = email;
            _phone            = phone;
            _address          = address;
            _status           = StudentStatus.Active;
            _registrationDate = DateTime.Now;
        }

        // ── Copy Constructor (deep copy before UpdateProfile) ────
        public Student(Student existing)
        {
            _studentId        = existing._studentId;
            _name             = existing._name;
            _dateOfBirth      = existing._dateOfBirth;
            _email            = existing._email;
            _phone            = existing._phone;
            _address          = new Address(existing._address.Street, existing._address.City,
                                            existing._address.State, existing._address.PinCode);
            _status           = existing._status;
            _registrationDate = existing._registrationDate;
        }

        // ── Validated Setters ────────────────────────────────────
        public void SetStudentId(string id)  => _studentId  = id;
        public void SetName(string name)     => _name       = Validator.ValidateName(name);
        public void SetEmail(string email)   => _email      = Validator.ValidateEmail(email);
        public void SetPhone(string phone)   => _phone      = Validator.ValidatePhone(phone);
        public void SetDateOfBirth(DateTime d) => _dateOfBirth = d;
        public void SetAddress(Address addr) => _address    = addr;

        public void Activate()   => _status = StudentStatus.Active;
        public void Deactivate() => _status = StudentStatus.Inactive;
        public bool IsActive()   => _status == StudentStatus.Active;

        public string StatusBadge => _status == StudentStatus.Inactive ? "[INACTIVE]" : "ACTIVE";

        // Single-line summary for listings
        public string GetSummary()
        {
            string badge = _status == StudentStatus.Inactive ? " [INACTIVE]" : "";
            string idCol  = (_studentId + badge).PadRight(20);
            string nameCol = _name.Length > 22 ? _name[..22] : _name.PadRight(22);
            string mailCol = _email.Length > 28 ? _email[..28] : _email.PadRight(28);
            return $"  {idCol}  {nameCol}  {mailCol}  {_phone}";
        }

        // Full detail block
        public string GetDetails() =>
            $"ID: {_studentId}  |  Name: {_name}  |  Email: {_email}  |  Phone: {_phone}  |  Age: {Age}  |  {_address}";

        public override string ToString() => GetDetails();
    }
}
