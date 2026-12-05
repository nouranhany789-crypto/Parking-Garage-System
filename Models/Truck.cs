namespace ParkingGarageSystem.Models;

public sealed class Truck : Vehicle
{
    public Truck(string licensePlate, string brand, string model) : base(licensePlate, brand, model) { }
    public override VehicleType Type => VehicleType.Truck;
    public override decimal HourlyRate => 40m;
    public override SlotType MinimumSlotType => SlotType.Large;
}
