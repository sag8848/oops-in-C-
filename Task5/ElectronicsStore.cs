using System;
using System.Collections.Generic;

namespace Workshop_5.Task5;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices =
        new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added successfully.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine("Device removed successfully.");
    }

    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();

            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone smartphone)
            {
                smartphone.EnableCamera();
            }

            Console.WriteLine("--------------------");
        }
    }
}