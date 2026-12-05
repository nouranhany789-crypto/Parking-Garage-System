namespace ParkingGarageSystem.Models;

public sealed class Car : Vehicle
{
    public Car(string licensePlate,string brand,string model):base(licensePlate, brand, model) { }
    public override decimal HourlyRate => 20m;
    public override SlotType MinimumSlotType => SlotType.Medium;
    public override VehicleType Type => VehicleType.Car;
   
}
    