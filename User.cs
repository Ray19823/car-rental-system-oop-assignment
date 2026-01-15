// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
User.cs - Person Class (Base)
----------------------------
Abstract base class for all people in the Car Rental System. Contains properties for name, date of birth, and password. Implements ToString method. Inherited by Customer and Staff, as specified in the class diagram.
*/

using System;
using System.Collections.Generic;

namespace CarRentalSystem
{
    public abstract class Person
    {
        public string Name { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string Password { get; set; } = string.Empty;

        public bool CheckPassword(string password)
        {
            return this.Password == password;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Date of Birth: {DateOfBirth:dd/MM/yyyy}";
        }
    }
}
