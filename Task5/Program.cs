using Workshop_5.Task5;
namespace Workshop_5;

class Program
{
    static void Main(string[] args)
    {
        // Create ElectronicsStore object
        ElectronicsStore store = new ElectronicsStore();

        // Create Laptop object
        Laptop laptop = new Laptop("Dell", 120000);

        // Create Smartphone object
        Smartphone smartphone = new Smartphone("Samsung", 80000);

        // Add devices to store
        store.AddDevice(laptop);
        store.AddDevice(smartphone);

        // Display all device details
        Console.WriteLine("\nAll Device Details:");

        store.ShowAllDeviceDetails();

        // Remove laptop from store
        store.RemoveDevice(laptop);

        // Display remaining devices
        Console.WriteLine("\nAfter Removing Laptop:");

        store.ShowAllDeviceDetails();
    }
}