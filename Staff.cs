// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
Staff.cs - Staff Class
---------------------
Represents a staff member in the Car Rental System, inheriting from Person. Contains the employee ID and ToString method. Can be extended for staff-specific features, as specified in the class diagram.
*/

namespace CarRentalSystem
{
    public class Staff : Person
    {
        public string EmployeeId { get; set; } = string.Empty;
        public override string ToString()
        {
            return $"EmployeeId: {EmployeeId}, {base.ToString()}";
        }
    }
}
