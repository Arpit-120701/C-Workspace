
using System;
using System.Collections.Generic;

// Car Class
class Car
{
    public string Make { get; set; }
    public string Model { get; set; }
    public double RentalPrice { get; set; }
    public bool IsAvailable { get; set; }

    // Constructor
    public Car(string make, string model,
               double rentalPrice, bool isAvailable)
    {
        Make = make;
        Model = model;
        RentalPrice = rentalPrice;
        IsAvailable = isAvailable;
    }

    // Display Car Details
    public void DisplayCar()
    {
        Console.WriteLine("Make: " + Make);
        Console.WriteLine("Model: " + Model);
        Console.WriteLine("Rental Price: Rs. " + RentalPrice);
        Console.WriteLine("Available: " +
            (IsAvailable ? "Yes" : "No"));
        Console.WriteLine("----------------------");
    }
}

// Car Rental Agency Class
class CarRentalAgency
{
    private List<Car> cars = new List<Car>();

    // Add Car
    public void AddCar(Car car)
    {
        cars.Add(car);
        Console.WriteLine("Car added successfully!");
    }

    // Display All Cars
    public void DisplayCars()
    {
        Console.WriteLine("\nCAR RENTAL LIST");
        Console.WriteLine("----------------------");

        foreach (Car car in cars)
        {
            car.DisplayCar();
        }
    }

    // Display Available Cars
    public void DisplayAvailableCars()
    {
        Console.WriteLine("\nAVAILABLE CARS");

        foreach (Car car in cars)
        {
            if (car.IsAvailable)
            {
                car.DisplayCar();
            }
        }
    }

    // Rent a Car
    public void RentCar(string model)
    {
        foreach (Car car in cars)
        {
            if (car.Model.Equals(
                model, StringComparison.OrdinalIgnoreCase)
                && car.IsAvailable)
            {
                car.IsAvailable = false;

                Console.WriteLine(
                    model + " rented successfully!");

                return;
            }
        }

        Console.WriteLine(
            "Car is not available for rent.");
    }

    // Return a Car
    public void ReturnCar(string model)
    {
        foreach (Car car in cars)
        {
            if (car.Model.Equals(
                model, StringComparison.OrdinalIgnoreCase)
                && !car.IsAvailable)
            {
                car.IsAvailable = true;

                Console.WriteLine(
                    model + " returned successfully!");

                return;
            }
        }

        Console.WriteLine(
            "Car was not rented or does not exist.");
    }
}

// Main Class
class Program
{
    static void Main()
    {
        // Create Rental Agency
        CarRentalAgency agency = new CarRentalAgency();

        // Add Cars
        agency.AddCar(new Car("Toyota", "Innova", 2000, true));
        agency.AddCar(new Car("Honda", "City", 1500, true));
        agency.AddCar(new Car("Hyundai", "Creta", 1800, false));
        agency.AddCar(new Car("Maruti", "Swift", 1000, true));

        // Display All Cars
        agency.DisplayCars();

        // Display Available Cars
        agency.DisplayAvailableCars();

        // Rent a Car
        agency.RentCar("Innova");

        // Display Available Cars Again
        agency.DisplayAvailableCars();

        // Return a Car
        agency.ReturnCar("Innova");

        // Display Final Car List
        agency.DisplayCars();
    }
}
