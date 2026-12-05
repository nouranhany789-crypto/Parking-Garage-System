namespace ParkingGarageSystem.Models;
public sealed class ParkingTicket
{
    public Vehicle Vehicle { get; }
    public ParkingSlot Slot { get; }
    public DateTime EntryTime { get; }
    public DateTime? ExitTime { get; private set;} // ? Nullable type
    public decimal? Fee { get; private set; }

    public ParkingTicket(Vehicle vehicle , ParkingSlot slot, DateTime entryTime)
    {
        //Instead of allowing incomplete tickets to be created, we reject their creation upfront.
        // That is a principle called Fail Fast: detect the error early instead of letting invalid data enter the system.
        Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
        Slot = slot ?? throw new ArgumentNullException(nameof(slot)); 
        EntryTime = entryTime;

    }

    public decimal Complete(DateTime exitTime)
    {
        if (ExitTime.HasValue)
            throw new InvalidOperationException("This Ticket has been already completed.");

        if (exitTime <= EntryTime)
            throw new ArgumentException("Exit time must be later than entry time.");

        ExitTime = exitTime;
        TimeSpan duration = exitTime - EntryTime;
        Fee = Vehicle.CalculateFee(duration);
        return Fee.Value;  /* The method is supposed to return a decimal, but Fee is a nullable (decimal?),
                            so we need to use .Value to return a non-nullable decimal. */

    }


}