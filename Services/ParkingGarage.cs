using ParkingGarageSystem.Models;

namespace ParkingGarageSystem.Services;
/*We used sealed to prevent new classes from inheriting from these classes and altering their behavior,
  as their business logic is fixed and does not need to be extended via inheritance.*/

/*The ParkingGarage class is responsible for managing the entire garage;
 * it tracks available and occupied slots, 
 * admits incoming vehicles and assigns them to suitable spots, 
 * logs their entry and exit, and calculates parking fees.*/
public sealed class ParkingGarage : IParkingService
{
    private readonly List<ParkingSlot> _slots;

    /*We used a Dictionary to quickly look up a vehicle's ticket using its license plate number.*/
    /*
      string = The key, representing the license plate number.

     ParkingTicket = The value, representing the ticket associated with that license plate.*/
    private readonly Dictionary<string, ParkingTicket> _activeTickets =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly List<ParkingTicket> _completedTickets = new();

    /* IEnumerable >> The constructor accepts any collection of ParkingSlot objects as long as it is iterable.
     * We don't need to enforce a specific way to construct or prepare the slots; 
     * we just need to receive a collection of them and start managing them.*/
    public ParkingGarage(IEnumerable<ParkingSlot> slots)
    {
        ArgumentNullException.ThrowIfNull(slots); //A Garage cannot be instantiated without specifying the parking slots it will manage.

        _slots = slots.ToList();

        if (_slots.Count == 0)
            throw new ArgumentException("A garage must contain at least one parking slot.", nameof(slots));

        /*Two parking slots cannot share the same ID,
         * as every slot in the garage must have a unique identifier to distinguish it from the others.*/

        if(_slots.Select(slot => slot.SlotId).Distinct().Count() != _slots.Count)
            throw new ArgumentException("Slot IDs must be unique.", nameof(slots));
    }
    public ParkingTicket ParkVehicle(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle);
        string plate = NormalizePlate(vehicle.LicensePlate);
        if (_activeTickets.ContainsKey(plate))
            throw new InvalidOperationException("This vehicle is already inside the garage");

        /*Selecting the smallest available parking slot that can accommodate the vehicle,
        rather than assigning a larger spot than needed.*/
        ParkingSlot? slot = _slots
            .Where(s => s.IsAvailable && s.CanFit(vehicle))/*Filter the slots and select those that are available (IsAvailable) 
                                                            * and can accommodate the vehicle's size (CanFit).*/
                                                            
            .OrderBy(s => s.Type) //Sort the parking slots from smallest to largest (Small, then Medium, then Large).
            .ThenBy(s => s.SlotId)//If multiple slots share the same size, select the one with the lowest ID first.
            .FirstOrDefault(); //Retrieve the first slot after filtering and sorting, or return null if no suitable slot is found.

        if (slot is null)
            throw new InvalidOperationException("No suitable parking slot is available.");
        DateTime entryTime = DateTime.Now;
        var ticket = new ParkingTicket(vehicle, slot, entryTime);
        slot.Occupy();
        _activeTickets.Add(plate,ticket);
        return ticket;
    }
    public decimal ExitVehicle(string licensePlate)
    {
        string plate = NormalizePlate(licensePlate);

        if (!_activeTickets.TryGetValue(plate, out ParkingTicket? ticket))
            throw new InvalidOperationException("No active parking record was found for this license plate.");


        DateTime exitTime = DateTime.Now;
        decimal fee = ticket.Complete(exitTime);

        // Release the slot only after the ticket has been completed successfully.
        ticket.Slot.Release();
        _activeTickets.Remove(plate);
        _completedTickets.Add(ticket);

        return fee;
    }
    public IReadOnlyCollection<ParkingSlot> GetSlots()
    {
        return _slots.AsReadOnly();
    }

    public IReadOnlyCollection<ParkingTicket> GetActiveTickets()
    {
        return _activeTickets.Values.ToList().AsReadOnly();
    }
    public static string NormalizePlate(string licensePlate)
    {
        if(string.IsNullOrWhiteSpace(licensePlate))
            throw new ArgumentException("License Plate cannot be empty",nameof(licensePlate));

        return licensePlate.Trim();
    }

}
