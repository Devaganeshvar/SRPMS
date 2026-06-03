// File: Utilities/StudentIDGenerator.cs
// OOP Concepts: Sealed Class, Singleton Pattern, Static Constructor,
//               Private Constructor, Static Variable, Instance Variable
using System;
namespace Project
{
    public sealed class StudentIDGenerator
    {
        // Static variable — only _instance is static (Singleton)
        private static StudentIDGenerator? _instance;
        private static readonly object _lock = new object();

        // Instance variable — _counter is NOT static (corrected per design doc)
        private int _counter;

        // Static constructor — initialises type on first access
        static StudentIDGenerator() { }

        // Private constructor — blocks direct instantiation
        private StudentIDGenerator() { _counter = 0; }

        // Static method — returns the singleton instance (thread-safe double-check)
        public static StudentIDGenerator GetInstance()
        {
            if (_instance == null)
                lock (_lock)
                    if (_instance == null)
                        _instance = new StudentIDGenerator();
            return _instance;
        }

        // Called on instance: GetInstance().GenerateId()
        public string GenerateId()
        {
            if (_counter >= 9999)
                throw new MaxIDReachedException("Student ID limit reached (STU-YYYY-9999). Contact system administrator.");
            _counter++;
            return $"STU-{DateTime.Now.Year}-{_counter:D4}";
        }

        public int CurrentCount => _counter;
    }
}
