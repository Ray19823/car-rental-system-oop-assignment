// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
Car.cs - Car Class
------------------
Represents a car in the Car Rental System. Contains properties for car ID, model, brand, rental rate, and availability. Implements methods to mark the car as rented or available, as specified in the class diagram.
*/

namespace CarRentalSystem
{
    public class Car
    {
        public string CarId { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public decimal RentalRate { get; set; }
        public bool IsAvailable { get; set; } = true;

        public void MarkAsRental() => IsAvailable = false;
        public void MarkAsAvailable() => IsAvailable = true;
    }
}
