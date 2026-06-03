// File: Models/Address.cs
// OOP Concepts: Composition (value object — cannot exist independently of Student)
namespace Project
{
    public class Address
    {
        public string Street  { get; set; } = "";
        public string City    { get; set; } = "";
        public string State   { get; set; } = "";
        public string PinCode { get; set; } = "";

        // Default constructor
        public Address() { }

        // Parameterized constructor
        public Address(string street, string city, string state, string pinCode)
        {
            Street  = street  ?? "";
            City    = city    ?? "";
            State   = state   ?? "";
            PinCode = pinCode ?? "";
        }

        public override string ToString() =>
            $"{Street}, {City}, {State} - {PinCode}";
    }
}
