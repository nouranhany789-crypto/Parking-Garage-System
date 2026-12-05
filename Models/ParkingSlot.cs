namespace ParkingGarageSystem.Models;

public sealed class ParkingSlot
{
    public int SlotId { get; } //encapsulation
    public SlotType Type { get; }
    public bool IsAvailable { get; private set; } = true; /* The setter will be private because its value will
                                                           be updated inside this class.*/
    public ParkingSlot(int slotId, SlotType type)
    {
        if(slotId < 0)
            throw new ArgumentOutOfRangeException (nameof(slotId), "Slot ID must be positive.");

        if (!Enum.IsDefined(type))
            throw new ArgumentException("Invalid slot type.", nameof(type));

        SlotId = slotId;
        Type = type; 
    }
    public bool CanFit(Vehicle vehicle)
    {
        ArgumentNullException.ThrowIfNull(vehicle); //Ensures that the vehicle parameter is not null 
        return Type >= vehicle.MinimumSlotType; 
    }

    public void Occupy()
    {
        if (!IsAvailable)
            throw new InvalidOperationException($"Slot {SlotId} is already occupied.");

        IsAvailable = false;
    }
    public void Release()
    {
        if(IsAvailable)
            throw new InvalidOperationException($"Slot {SlotId} is already empty.");

        IsAvailable = true;

    }

}
