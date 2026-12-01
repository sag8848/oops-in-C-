namespace Workshop_5.Task5;

public class Smartphone : ElectronicDevice
{
    public Smartphone(string brand, double price)
        : base(brand, price)
    {
    }

    public override void ShowInfo()
    {
        Console.WriteLine("Smartphone Information");
        Console.WriteLine("Brand: " + Brand);
        Console.WriteLine("Price: " + Price);
    }

    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is enabled.");
    }
}