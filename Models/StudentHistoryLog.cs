// File: Models/StudentHistoryLog.cs
// OOP Concepts: Encapsulation, Immutability (readonly properties, no setters, append-only list)
using System;
namespace Project
{
    public class StudentHistoryLog
    {
        // All properties are readonly — audit log immutability enforced (FR-7.3)
        public string   LogId        { get; }
        public string   StudentId    { get; }
        public string   StudentName  { get; }
        public string   ChangedBy    { get; }
        public string   FieldChanged { get; }
        public string   OldValue     { get; }
        public string   NewValue     { get; }
        public DateTime Timestamp    { get; }

        public StudentHistoryLog(Student studentRef, string changedBy,
            string fieldChanged, string oldValue, string newValue)
        {
            LogId        = Guid.NewGuid().ToString("N")[..8].ToUpper();
            StudentId    = studentRef.StudentId;
            StudentName  = studentRef.Name;
            ChangedBy    = changedBy;
            FieldChanged = fieldChanged;
            OldValue     = oldValue;
            NewValue     = newValue;
            Timestamp    = DateTime.Now;
        }

        public string GetSummary() =>
            $"  {Timestamp:yyyy-MM-dd HH:mm:ss}  {FieldChanged,-18}  {OldValue,-25}  →  {NewValue,-25}  by {ChangedBy}";

        public override string ToString() => GetSummary();
    }
}
