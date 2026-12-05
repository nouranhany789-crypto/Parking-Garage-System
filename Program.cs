using ParkingGarageSystem.Models;
using ParkingGarageSystem.Services;

namespace ParkingGarageSystem;

internal class Program
{
    private static readonly IParkingService Garage = CreateGarage();

    private static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n===== PARKING GARAGE SYSTEM =====");
            Console.WriteLine("1. Park a vehicle");
            Console.WriteLine("2. Exit a vehicle");
            Console.WriteLine("3. Show parking slots");
            Console.WriteLine("4. Show vehicles inside");
            Console.WriteLine("0. Exit application");
            Console.Write("Choose: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ParkVehicle();
                        break;
                    case "2":
                        ExitVehicle();
                        break;
                    case "3":
                        ShowSlots();
                        break;
                    case "4":
                        ShowActiveVehicles();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid menu choice. Try again.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Input error: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Operation failed: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }
        }
    }

    private static IParkingService CreateGarage()
    {
        var slots = new List<ParkingSlot>
        {
            new(1, SlotType.Small),
            new(2, SlotType.Small),
            new(3, SlotType.Medium),
            new(4, SlotType.Medium),
            new(5, SlotType.Large)
        };

        return new ParkingGarage(slots);
    }

    private static void ParkVehicle()
    {
        Console.WriteLine("\nVehicle type: 1. Motorcycle  2. Car  3. Truck");
        Console.Write("Choose type: ");
        string? typeChoice = Console.ReadLine();

        Console.Write("License plate: ");
        string plate = Console.ReadLine() ?? "";

        Console.Write("Brand: ");
        string brand = Console.ReadLine() ?? "";

        Console.Write("Model: ");
        string model = Console.ReadLine() ?? "";

        Vehicle vehicle = typeChoice switch
        {
            "1" => new Motorcycle(plate, brand, model),
            "2" => new Car(plate, brand, model),
            "3" => new Truck(plate, brand, model),
            _ => throw new ArgumentException("Please choose a valid vehicle type.")
        };

        ParkingTicket ticket = Garage.ParkVehicle(vehicle);

        Console.WriteLine("Vehicle parked successfully.");
        Console.WriteLine($"Assigned slot: {ticket.Slot.SlotId} ({ticket.Slot.Type})");
        Console.WriteLine($"Entry time: {ticket.EntryTime}");
    }

    private static void ExitVehicle()
    {
        Console.Write("\nEnter license plate: ");
        string plate = Console.ReadLine() ?? "";

        decimal fee = Garage.ExitVehicle(plate);

        Console.WriteLine("Vehicle exited successfully.");
        Console.WriteLine($"Total parking fee: {fee:0.00} EGP");
    }

    private static void ShowSlots()
    {
        Console.WriteLine("\n--- Parking Slots ---");

        foreach (ParkingSlot slot in Garage.GetSlots().OrderBy(s => s.SlotId))
        {
            string status = slot.IsAvailable ? "Available" : "Occupied";
            Console.WriteLine($"Slot {slot.SlotId} | {slot.Type} | {status}");
        }
    }

    private static void ShowActiveVehicles()
    {
        IReadOnlyCollection<ParkingTicket> tickets = Garage.GetActiveTickets();

        Console.WriteLine("\n--- Vehicles Inside Garage ---");

        if (tickets.Count == 0)
        {
            Console.WriteLine("There are no vehicles inside the garage.");
            return;
        }

        foreach (ParkingTicket ticket in tickets)
        {
            Console.WriteLine(
                $"{ticket.Vehicle.Type} | {ticket.Vehicle.LicensePlate} | " +
                $"{ticket.Vehicle.Brand} {ticket.Vehicle.Model} | " +
                $"Slot {ticket.Slot.SlotId} | Entry: {ticket.EntryTime}");
        }
    }
}
