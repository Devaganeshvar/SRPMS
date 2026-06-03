// File: Interfaces/Interfaces.cs
// OOP Concepts: Interface contracts — method signatures only
using System.Collections.Generic;
namespace Project
{
    public interface IUserProfile
    {
        void ViewProfile();
        void UpdateContactInfo(string newEmail, string newPhone);
        void ChangePassword(string oldPassword, string newPassword);
    }

    public interface ISearchable
    {
        List<Student> Search(string query);
        List<Student> GetAll();
        Student GetById(string id);
    }
}
