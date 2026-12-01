namespace Workshop_5;

public class Printer
{
    // Method 1: Accepts a string
    public void Print(string message)
    {
        Console.WriteLine(message);
    }

    // Method 2: Accepts an integer
    public void Print(int number)
    {
        Console.WriteLine(number);
    }

    // Method 3: Accepts a string and an integer
    public void Print(string message, int count)
    {
        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine(message);
        }
    }
}