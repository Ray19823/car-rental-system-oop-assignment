// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
RentalTransaction.cs - Transaction Class
---------------------------------------
Represents a rental transaction in the Car Rental System. Contains properties for transaction ID, customer ID, car, rental and return dates, and rental fee. Implements methods to complete the transaction and print details, as specified in the class diagram.
*/

using System;

namespace CarRentalSystem
{
    public class RentalTransaction
    {
        public static int TransactionCounter = 1;
        public int TransactionId { get; set; }
        public string CustomerId { get; set; }
        public Car Car { get; set; } // Reference to Car object
        public DateTime RentDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal RentalFee { get; set; }

        public RentalTransaction(string customerId, Car car, DateTime rentDate)
        {
            TransactionId = TransactionCounter++;
            CustomerId = customerId;
            Car = car;
            RentDate = rentDate;
        }

        public void CompleteTransaction(DateTime returnDate, decimal rate)
        {
            ReturnDate = returnDate;
            int days = (int)Math.Ceiling((ReturnDate.Value - RentDate).TotalDays);
            if (days < 1) days = 1;
            RentalFee = days * rate;
        }

        public override string ToString()
        {
            string returnDate = ReturnDate.HasValue ? ReturnDate.Value.ToString("dd/MM/yyyy") : "";
            return $"TransactionId: {TransactionId}, CarId: {Car.CarId}, CustomerId: {CustomerId}, RentDate: {RentDate:dd/MM/yyyy}, ReturnDate: {returnDate}, Fee: {RentalFee}";
        }
    }
}
