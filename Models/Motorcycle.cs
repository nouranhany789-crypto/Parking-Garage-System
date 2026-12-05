namespace ParkingGarageSystem.Models;
public sealed class Motorcycle : Vehicle
{
    public Motorcycle(string licensePlate, string brand, string model) : base(licensePlate, brand, model) { }
    public override SlotType MinimumSlotType => SlotType.Small;
    public override decimal HourlyRate => 10m;
    public override VehicleType Type => VehicleType.Motorcycle;
}