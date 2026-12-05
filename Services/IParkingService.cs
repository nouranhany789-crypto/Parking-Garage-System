using ParkingGarageSystem.Models;

namespace ParkingGarageSystem.Services;   

// interface >> define what a parking service must provide
public interface IParkingService
{
    ParkingTicket ParkVehicle(Vehicle vehicle);
    /* we need the complete Vehicle details (type, make, model, and license plate) 
      to assign the most suitable parking slot*/
    decimal ExitVehicle(string licensePlate);
    /* we only need the license plate number to look up the vehicle's active ticket and check it out,
        there is no need to send the entire vehicle object.*/
    IReadOnlyCollection<ParkingSlot> GetSlots();
    /* We went with IReadOnlyCollection instead of List so anyone using the interface can only read the items,
    * without being able to add, remove, or change them directly.*/

    /*The Garage needs to track all parking slots to determine which ones are available and which are occupied.*/
    IReadOnlyCollection<ParkingTicket> GetActiveTickets();
    /*The Garage needs to track all active tickets 
      to keep tabs on vehicles currently parked and check them out upon request.*/

}