using System;


namespace Workshop_5;

class Program
{
    static void Main(string[] args)
    {
        //Encapsulation
        BankAccount account = new BankAccount("ACC101", 5000);

        Console.WriteLine("Account Number: " + account.AccountNumber);
        Console.WriteLine("Initial Balance: " + account.Balance);

        account.Deposit(2000);

        account.Withdraw(1000);

        Console.WriteLine("Remaining Balance: " + account.Balance);
        
        // inheritance
        // Creating Car object
        Car car = new Car("Toyota", 180, 5);

        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();

        // Creating Motorcycle object
        Motorcycle bike = new Motorcycle("Yamaha", 120, "Sports");

        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
        
        //Polymorphism
        Printer printer = new Printer();

        // Calling first method
        printer.Print("Hello World");

        // Calling second method
        printer.Print(100);

        // Calling third method
        printer.Print("Welcome to C#", 3);
        
    }
}
