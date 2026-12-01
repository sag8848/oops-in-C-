using System;

namespace Workshop_5.Task4;

class Program
{
    static void Main(string[] args)
    {
        // Creating Car object
        Car car = new Car();

        car.Display();
        car.StartEngine();
        car.StopEngine();

        Console.WriteLine();

        // Creating Bike object
        Task4.Bike bike = new Task4.Bike();

        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}