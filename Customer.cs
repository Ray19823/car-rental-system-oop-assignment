// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
Customer.cs - Customer Class
---------------------------
Represents a customer in the Car Rental System, inheriting from Person. Contains properties for customer ID and rental history. Implements methods for renting and returning cars, and printing rental history, as specified in the class diagram.
*/

using System;
using System.Collections.Generic;

namespace CarRentalSystem
{
    public class Customer : Person
    {
        public string CustomerId { get; set; } = string.Empty;
        public List<RentalTransaction> RentalHistory { get; set; } = new List<RentalTransaction>();

        public RentalTransaction RentCar(Car car, DateTime rentDate)
        {
            var transaction = new RentalTransaction(CustomerId, car, rentDate);
            RentalHistory.Add(transaction);
            return transaction;
        }

        public bool ReturnCar(Car car, DateTime returnDate)
        {
            var transaction = RentalHistory.FindLast(t => t.Car.CarId == car.CarId && !t.ReturnDate.HasValue);
            if (transaction == null) return false;
            transaction.CompleteTransaction(returnDate, car.RentalRate);
            return true;
        }

        public void PrintRentalHistory()
        {
            foreach (var t in RentalHistory)
                Console.WriteLine(t.ToString());
        }

        public override string ToString()
        {
            return $"CustomerId: {CustomerId}, {base.ToString()}";
        }
    }
}
