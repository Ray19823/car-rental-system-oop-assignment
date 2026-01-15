// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
RentalCompany.cs - RentalCompany Class
-------------------------------------
Manages the staff, cars, customers, and rental transactions for the Car Rental System. Implements methods for adding/removing cars and customers, adding transactions, and displaying all cars and customers, as specified in the class diagram.
*/

using System.Collections.Generic;
using System;
using System.IO;
using System.Globalization;

namespace CarRentalSystem
{
    public class RentalCompany
    {
        public List<Staff> Staff { get; set; } = new List<Staff>();
        public List<Car> CarList { get; set; } = new List<Car>();
        public List<Customer> CustomerList { get; set; } = new List<Customer>();
        public List<RentalTransaction> TransactionList { get; set; } = new List<RentalTransaction>();

        public void LoadData(string carsFile, string customersFile, string staffFile)
        {
            // Load Cars
            if (File.Exists(carsFile))
            {
                var carLines = File.ReadAllLines(carsFile);
                CarList.Clear();
                for (int i = 0; i < carLines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(carLines[i])) continue;
                    if (carLines[i].StartsWith("CarId,")) continue; // skip header
                    var parts = carLines[i].Split(',');
                    if (parts.Length < 5) continue;
                    bool isAvailable = parts[4].Trim().Equals("Y", StringComparison.OrdinalIgnoreCase);
                    CarList.Add(new Car
                    {
                        CarId = parts[0],
                        Model = parts[1],
                        Brand = parts[2],
                        RentalRate = decimal.Parse(parts[3]),
                        IsAvailable = isAvailable
                    });
                }
            }

            // Load Customers
            CustomerList.Clear();
            if (File.Exists(customersFile))
            {
                var customerLines = File.ReadAllLines(customersFile);
                for (int i = 0; i < customerLines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(customerLines[i])) continue;
                    var parts = customerLines[i].Split(',');
                    if (parts.Length < 4) continue;
                    DateTime dob = DateTime.TryParseExact(parts[1], "dd/MM/yyyy", null, DateTimeStyles.None, out var dt) ? dt : DateTime.MinValue;
                    CustomerList.Add(new Customer
                    {
                        Name = parts[0],
                        DateOfBirth = dob,
                        CustomerId = parts[2],
                        Password = parts[3]
                    });
                }
            }

            // Load Staff
            Staff.Clear();
            if (File.Exists(staffFile))
            {
                var staffLines = File.ReadAllLines(staffFile);
                for (int i = 0; i < staffLines.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(staffLines[i])) continue;
                    var parts = staffLines[i].Split(',');
                    if (parts.Length < 4) continue;
                    DateTime dob = DateTime.TryParseExact(parts[1], "dd/MM/yyyy", null, DateTimeStyles.None, out var dt) ? dt : DateTime.MinValue;
                    Staff.Add(new Staff
                    {
                        Name = parts[0],
                        DateOfBirth = dob,
                        EmployeeId = parts[2],
                        Password = parts[3]
                    });
                }
            }
        }

        public void SaveData(string carsFile, string customersFile, string staffFile)
        {
            SaveCars(carsFile);
            SaveCustomers(customersFile);
            SaveStaff(staffFile);
        }

        public Customer? FindCustomerById(string id)
        {
            return CustomerList.Find(c => c.CustomerId == id);
        }

        public Car? FindCarById(string id)
        {
            return CarList.Find(c => c.CarId == id);
        }

        public void SaveCars(string carsFile)
        {
            var lines = new List<string>();
            foreach (var car in CarList)
            {
                lines.Add($"{car.CarId},{car.Model},{car.Brand},{car.RentalRate},{(car.IsAvailable ? "Y" : "N")}");
            }
            File.WriteAllLines(carsFile, lines);
        }

        public void SaveCustomers(string customersFile)
        {
            var lines = new List<string>();
            foreach (var customer in CustomerList)
                lines.Add($"{customer.Name},{customer.DateOfBirth:dd/MM/yyyy},{customer.CustomerId},{customer.Password}");
            File.WriteAllLines(customersFile, lines);
        }

        public void SaveStaff(string staffFile)
        {
            var lines = new List<string>();
            foreach (var staff in Staff)
                lines.Add($"{staff.Name},{staff.DateOfBirth:dd/MM/yyyy},{staff.EmployeeId},{staff.Password}");
            File.WriteAllLines(staffFile, lines);
        }

        public void AddCar(Car car) => CarList.Add(car);
        public bool RemoveCar(string carId)
        {
            var car = CarList.Find(c => c.CarId == carId);
            if (car != null) { CarList.Remove(car); return true; }
            return false;
        }
        public void AddCustomer(Customer customer) => CustomerList.Add(customer);
        public bool RemoveCustomer(string customerId)
        {
            var customer = CustomerList.Find(c => c.CustomerId == customerId);
            if (customer != null) { CustomerList.Remove(customer); return true; }
            return false;
        }
        public void AddTransaction(RentalTransaction transaction) => TransactionList.Add(transaction);
        public void DisplayAllCars()
        {
            foreach (var car in CarList)
                Console.WriteLine(car.ToString());
        }
        public void DisplayAllCustomers()
        {
            foreach (var customer in CustomerList)
                Console.WriteLine(customer.ToString());
        }
    }
}
