namespace Workshop_5.Task5;

public class Laptop : ElectronicDevice
{
    public Laptop(string brand, double price)
        : base(brand, price)
    {
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Laptop Information");
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Price: " + Price);
    }

    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is turned on.");
    }
}