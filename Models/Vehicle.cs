namespace ParkingGarageSystem.Models;
//Abstraction:every vehicle shares these properties and behaviors.
public abstract class Vehicle
{
    /* We used get only in the Vehicle class 
     because we want the vehicle's basic information to remain unchanged after the object is created.
     We don't need to modify this information while the vehicle is inside the garage.*/
    public string LicensePlate { get; } // encapsulation
    public string Brand { get; }
    public string Model { get; }

    /*We used abstract properties instead of concrete values 
     because Vehicle cannot determine the rate or required parking spot size for every vehicle type.*/

    /*Any class that inherits from Vehicle must provide a property named HourlyRate,
     though I won't specify its value here.*/
    public abstract decimal HourlyRate { get; }
    public abstract VehicleType Type { get; }
    public abstract SlotType MinimumSlotType { get; }

    protected Vehicle(string licensePlate,string brand,string model)
    {
        LicensePlate = ValidateText(licensePlate, nameof(licensePlate));
        Brand = ValidateText(brand, nameof(brand));
        Model = ValidateText(model, nameof(model));
    }


    public decimal CalculateFee(TimeSpan parkingDuration)
    {
        if(parkingDuration < TimeSpan.Zero)
           throw new ArgumentOutOfRangeException(nameof(parkingDuration));

        // any positive part of an hour is charged as a full hour
        decimal hours = (decimal)Math.Ceiling(parkingDuration.TotalHours);
        return hours * HourlyRate;
    }
    public string ValidateText(string value,string parameterName)
    {
        if(string.IsNullOrWhiteSpace(value))
           throw new ArgumentException("This field cannot be empty.", parameterName);                       
        
        return value.Trim();
    }
}