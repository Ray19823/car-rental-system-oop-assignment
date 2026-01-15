// Student Number : 2187224G
// Student Name : Ang Ming Teck

/*
Program.cs - Main Program
------------------------
Entry point and main menu logic for the Car Rental System. Implements all user and staff menus, feature selection, and coordinates the use of all classes as specified in the class diagram and assignment requirements.
*/

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace CarRentalSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            string carFile = Path.Combine("DataFiles", "cars.csv");
            string customerFile = Path.Combine("DataFiles", "customers.csv");
            string staffFile = Path.Combine("DataFiles", "staff.csv");
            RentalCompany company = new RentalCompany();
            company.LoadData(carFile, customerFile, staffFile);
            // Print number of records loaded
            Console.WriteLine("Welcome to the Car Rental Company");
            Console.WriteLine($"{company.CarList.Count} cars loaded!");
            Console.WriteLine($"{company.CustomerList.Count} customers loaded!");
            while (true)
            {
                Console.WriteLine("\n===== Car Rental System =====");
                Console.WriteLine("1. Staff Login");
                Console.WriteLine("2. Customer Login");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;
                if (choice == "1")
                    StaffLogin(company);
                else if (choice == "2")
                    CustomerLogin(company);
                else if (choice == "0")
                {
                    company.SaveData(carFile, customerFile, staffFile);
                    Console.WriteLine("Thank you for using the Car Rental System. Goodbye!");
                    break;
                }
                else
                    Console.WriteLine("Invalid choice. Please try again.");
            }
        }

        static void StaffLogin(RentalCompany company)
        {
            Console.Write("Enter staff employee id: ");
            string staffId = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter password: ");
            string staffPassword = Console.ReadLine() ?? string.Empty;
            var staff = company.Staff.Find(s => s.EmployeeId == staffId && s.Password == staffPassword);
            if (staff != null)
            {
                Console.WriteLine("Staff login successful!");
                StaffMenu(company);
            }
            else
            {
                Console.WriteLine("Invalid staff credentials.");
            }
        }

        static void StaffMenu(RentalCompany company)
        {
            while (true)
            {
                Console.WriteLine("\n===== Staff Menu =====");
                Console.WriteLine("1. Display All Customers");
                Console.WriteLine("2. Display All Cars");
                Console.WriteLine("3. Register a Customer");
                Console.WriteLine("4. Add a Car");
                Console.WriteLine("5. Remove a Car");
                Console.WriteLine("6. View Transactions");
                Console.WriteLine("7. Reset Customer Password");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;
                if (choice == "1")
                    PrintCustomers(company);
                else if (choice == "2")
                    PrintCars(company);
                else if (choice == "3")
                    RegisterCustomer(company);
                else if (choice == "4")
                    AddCar(company);
                else if (choice == "5")
                    RemoveCar(company);
                else if (choice == "6")
                    PrintTransactionsWithFilters(company);
                else if (choice == "7")
                    ResetCustomerPassword(company);
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Invalid choice. Please try again.");
            }
        }

        static void PrintCustomers(RentalCompany company)
        {
            Console.WriteLine("\nAll Customers");
            Console.WriteLine("Customer ID   Name           Date of Birth");
            foreach (var customer in company.CustomerList)
            {
                Console.WriteLine($"{customer.CustomerId,-12} {customer.Name,-14} {customer.DateOfBirth:dd/MM/yyyy}");
            }
        }

        static void PrintCars(RentalCompany company)
        {
            Console.WriteLine("\nAll Cars");
            Console.WriteLine("Car ID  Model        Brand      Rental Rate  Availability");
            foreach (var car in company.CarList)
            {
                string avail = car.IsAvailable ? "YES" : "NO";
                Console.WriteLine($"{car.CarId,-7} {car.Model,-12} {car.Brand,-10} ${car.RentalRate,-11} {avail}");
            }
        }

        static void RegisterCustomer(RentalCompany company)
        {
            Console.WriteLine("Register a Customer");
            Console.Write("Enter the customer name: ");
            string name = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name is required.");
                return;
            }
            Console.Write("Enter the date of birth in dd/mm/yyyy format: ");
            string dobStr = Console.ReadLine() ?? string.Empty;
            if (!DateTime.TryParseExact(dobStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dob))
            {
                Console.WriteLine("Invalid date format. Please use dd/mm/yyyy.");
                return;
            }
            Console.Write("Enter the customer id: ");
            string id = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(id))
            {
                Console.WriteLine("Customer ID is required.");
                return;
            }
            if (company.CustomerList.Exists(c => c.CustomerId == id))
            {
                Console.WriteLine("Customer ID already exists.");
                return;
            }
            company.CustomerList.Add(new Customer { Name = name, DateOfBirth = dob, CustomerId = id, Password = "pass1234" });
            Console.WriteLine($"The customer {name} added");
        }

        static void AddCar(RentalCompany company)
        {
            Console.WriteLine("Add a Car");
            Console.Write("Enter the car ID: ");
            string carId = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(carId))
            {
                Console.WriteLine("Car ID is required.");
                return;
            }
            if (company.CarList.Exists(c => c.CarId == carId))
            {
                Console.WriteLine("Car ID already exists.");
                return;
            }
            Console.Write("Enter the model: ");
            string model = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(model))
            {
                Console.WriteLine("Model is required.");
                return;
            }
            Console.Write("Enter the brand: ");
            string brand = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(brand))
            {
                Console.WriteLine("Brand is required.");
                return;
            }
            Console.Write("Enter the rental rate: ");
            string rateStr = Console.ReadLine() ?? string.Empty;
            if (!decimal.TryParse(rateStr, out decimal rate) || rate <= 0)
            {
                Console.WriteLine("Invalid rental rate. Please enter a positive number.");
                return;
            }
            var car = new Car { CarId = carId, Model = model, Brand = brand, RentalRate = rate, IsAvailable = true };
            company.CarList.Add(car);
            // Append to cars.csv
            string carFile = Path.Combine("DataFiles", "cars.csv");
            File.AppendAllText(carFile, $"\n{car.CarId},{car.Model},{car.Brand},{car.RentalRate},Y");
            Console.WriteLine($"The car with id {carId} added to list as well as file");
        }

        static void RemoveCar(RentalCompany company)
        {
            Console.WriteLine("Remove a Car");
            Console.Write("Enter the car id to remove: ");
            string carId = Console.ReadLine() ?? string.Empty;
            var car = company.CarList.Find(c => c.CarId == carId);
            if (car == null)
            {
                Console.WriteLine("Car not found.");
                return;
            }
            company.CarList.Remove(car);
            // Remove from cars.csv
            string carFile = Path.Combine("DataFiles", "cars.csv");
            var lines = new List<string>(File.ReadAllLines(carFile));
            lines.RemoveAll(l => l.Split(',')[0] == carId);
            File.WriteAllLines(carFile, lines);
            Console.WriteLine($"Car {carId} removed successfully!\nThe car with ID {carId} removed from file successfully!");
        }

        static void CustomerLogin(RentalCompany company)
        {
            Console.Write("Enter customer ID: ");
            string customerId = Console.ReadLine() ?? string.Empty;
            Console.Write("Enter password: ");
            string customerPassword = Console.ReadLine() ?? string.Empty;
            var customer = company.CustomerList.Find(c => c.CustomerId == customerId && c.Password == customerPassword);
            if (customer != null)
            {
                Console.WriteLine($"Welcome, {customer.Name}!");
                CustomerMenu(company, customer);
            }
            else
            {
                Console.WriteLine("Invalid customer credentials.");
            }
        }

        static void CustomerMenu(RentalCompany company, Customer customer)
        {
            while (true)
            {
                Console.WriteLine("\n===== Customer Menu =====");
                Console.WriteLine("1. Display All Cars");
                Console.WriteLine("2. Rent a Car");
                Console.WriteLine("3. Return a Car");
                Console.WriteLine("4. View Rental History");
                Console.WriteLine("5. Update Password");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine() ?? string.Empty;
                if (choice == "1")
                    PrintCars(company);
                else if (choice == "2")
                    RentCar(company, customer);
                else if (choice == "3")
                    ReturnCar(company, customer);
                else if (choice == "4")
                    ViewRentalHistory(company, customer);
                else if (choice == "5")
                    UpdatePassword(company, customer);
                else if (choice == "0")
                    break;
                else
                    Console.WriteLine("Invalid choice. Please try again.");
            }
        }

        static void PrintTransactionsWithFilters(RentalCompany company)
        {
            Console.WriteLine("\n--- Transaction Filters ---");
            Console.WriteLine("1. All Transactions");
            Console.WriteLine("2. By Customer ID");
            Console.WriteLine("3. By Car ID");
            Console.WriteLine("4. By Rental Period");
            Console.WriteLine("5. Cars Not Returned");
            Console.WriteLine("6. Back");
            Console.Write("Enter your choice: ");
            string filterChoice = Console.ReadLine() ?? string.Empty;
            List<RentalTransaction> filtered = new List<RentalTransaction>(company.TransactionList);
            if (filterChoice == "2")
            {
                Console.Write("Enter Customer ID: ");
                string cid = Console.ReadLine() ?? string.Empty;
                filtered = filtered.FindAll(t => t.CustomerId == cid);
            }
            else if (filterChoice == "3")
            {
                Console.Write("Enter Car ID: ");
                string carId = Console.ReadLine() ?? string.Empty;
                filtered = filtered.FindAll(t => t.Car.CarId == carId);
            }
            else if (filterChoice == "4")
            {
                Console.Write("Enter start date (dd/MM/yyyy): ");
                string startStr = Console.ReadLine() ?? string.Empty;
                Console.Write("Enter end date (dd/MM/yyyy): ");
                string endStr = Console.ReadLine() ?? string.Empty;
                if (!DateTime.TryParseExact(startStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime start) ||
                    !DateTime.TryParseExact(endStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime end))
                {
                    Console.WriteLine("Invalid date format.");
                    return;
                }
                filtered = filtered.FindAll(t => t.RentDate >= start && t.RentDate <= end);
            }
            else if (filterChoice == "5")
            {
                filtered = filtered.FindAll(t => !t.ReturnDate.HasValue);
            }
            else if (filterChoice == "6")
            {
                return;
            }
            if (filtered.Count == 0)
            {
                Console.WriteLine("No transactions found for this filter.");
                return;
            }
            Console.WriteLine("\n--- Transactions List ---");
            foreach (var t in filtered)
            {
                string returnDate = t.ReturnDate.HasValue ? t.ReturnDate.Value.ToString("dd/MM/yyyy") : "";
                Console.WriteLine($"TransactionId: {t.TransactionId}, CarId: {t.Car.CarId}, CustomerId: {t.CustomerId}, RentDate: {t.RentDate:dd/MM/yyyy}, ReturnDate: {returnDate}, Fee: {t.RentalFee}");
            }
        }

        static void UpdatePassword(RentalCompany company, Customer customer)
        {
            Console.Write("Enter current password: ");
            string oldPassword = Console.ReadLine() ?? string.Empty;
            if (customer.Password != oldPassword)
            {
                Console.WriteLine("Incorrect current password.");
                return;
            }
            Console.Write("Enter new password: ");
            string newPassword = Console.ReadLine() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                Console.WriteLine("New password cannot be empty.");
                return;
            }
            customer.Password = newPassword;
            company.SaveCustomers(Path.Combine("DataFiles", "customers.csv"));
            Console.WriteLine("Password updated successfully.");
        }

        static void ResetCustomerPassword(RentalCompany company)
        {
            Console.Write("Enter Customer ID to reset password: ");
            string cid = Console.ReadLine() ?? string.Empty;
            var customer = company.CustomerList.Find(c => c.CustomerId == cid);
            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }
            customer.Password = "pass1234";
            company.SaveCustomers(Path.Combine("DataFiles", "customers.csv"));
            Console.WriteLine($"Password for customer {cid} has been reset to 'pass1234'.");
        }

        static void RentCar(RentalCompany company, Customer customer)
        {
            Console.Write("Enter Car ID to rent: ");
            string carId = Console.ReadLine() ?? string.Empty;
            var car = company.CarList.Find(c => c.CarId == carId);
            if (car == null)
            {
                Console.WriteLine("Car not found.");
                return;
            }
            if (!car.IsAvailable)
            {
                Console.WriteLine("The car is not available!");
                return;
            }
            Console.Write("Enter the rental start date (dd/MM/yyyy): ");
            string dateStr = Console.ReadLine() ?? string.Empty;
            if (!DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime rentDate))
            {
                Console.WriteLine("Invalid date format. Please use dd/mm/yyyy.");
                return;
            }
            car.IsAvailable = false;
            var transaction = new RentalTransaction(customer.CustomerId, car, rentDate);
            company.TransactionList.Add(transaction);
            customer.RentalHistory.Add(transaction);
            Console.WriteLine($"You have rented {car.Brand} {car.Model}\nTransaction ID: {transaction.TransactionId} Customer ID: {customer.CustomerId} Car ID: {car.CarId} Rent Date: {rentDate:dd/MM/yyyy} Return Date:");
        }

        static void ReturnCar(RentalCompany company, Customer customer)
        {
            Console.Write("Enter Car ID to return: ");
            string carId = Console.ReadLine() ?? string.Empty;
            var transaction = company.TransactionList.FindLast(t => t.Car.CarId == carId && t.CustomerId == customer.CustomerId && !t.ReturnDate.HasValue);
            if (transaction == null)
            {
                Console.WriteLine("No active rental found for this car.");
                return;
            }
            Console.Write("Enter the rental end date (dd/MM/yyyy): ");
            string dateStr = Console.ReadLine() ?? string.Empty;
            if (!DateTime.TryParseExact(dateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime returnDate))
            {
                Console.WriteLine("Invalid date format. Please use dd/mm/yyyy.");
                return;
            }
            if (returnDate < transaction.RentDate)
            {
                Console.WriteLine("Return date cannot be before rent date.");
                return;
            }
            transaction.CompleteTransaction(returnDate, transaction.Car.RentalRate);
            var car = company.CarList.Find(c => c.CarId == carId);
            if (car != null) car.IsAvailable = true;
            int days = Math.Max(1, ((transaction.ReturnDate ?? returnDate) - transaction.RentDate).Days);
            Console.WriteLine($"Rental Completed: {days} day(s), Total Fee: ${transaction.RentalFee}\nTransaction ID: {transaction.TransactionId} Customer ID: {transaction.CustomerId} Car ID: {transaction.Car.CarId} Rent Date: {transaction.RentDate:dd/MM/yyyy} Return Date: {transaction.ReturnDate:dd/MM/yyyy}!");
        }

        static void ViewRentalHistory(RentalCompany company, Customer customer)
        {
            Console.WriteLine("Rental History");
            var history = company.TransactionList.FindAll(t => t.CustomerId == customer.CustomerId);
            if (history.Count == 0)
            {
                Console.WriteLine("No rental history found.");
                return;
            }
            foreach (var t in history)
            {
                string returnDate = t.ReturnDate.HasValue ? t.ReturnDate.Value.ToString("dd/MM/yyyy") : "";
                Console.WriteLine($"Transaction ID: {t.TransactionId} Customer ID: {t.CustomerId} Car ID: {t.Car.CarId} Rent Date: {t.RentDate:dd/MM/yyyy} Return Date: {returnDate}");
            }
        }
    }
}