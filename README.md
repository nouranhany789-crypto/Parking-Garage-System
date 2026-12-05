# Parking Garage Management System

## Main operations

1. Park a vehicle.
2. Exit a vehicle and calculate its fee.
3. Display all parking slots and their status.
4. Display vehicles currently inside the garage.

## Business rules and design decisions

- Supported vehicles: Motorcycle, Car, Truck.
- Hourly rates: Motorcycle = 10 EGP, Car = 20 EGP, Truck = 40 EGP.
- Any positive fraction of an hour is rounded up to a full hour.
- Minimum slot requirements: Motorcycle = Small, Car = Medium, Truck = Large.
- A larger slot can fit a vehicle that requires a smaller slot.
- The garage selects the smallest available suitable slot first.
- A license plate cannot have two active parking records. Plate comparison ignores letter casing and surrounding spaces.
- A garage must have at least one slot, and slot IDs must be unique.
- A slot cannot be occupied twice or released while already empty.
- A vehicle must have a valid non-empty license plate, brand, and model.
- An exit is rejected if the vehicle is not currently inside.
- Exit time must be later than entry time.


## OOP concepts used

- **Classes and Objects:** Vehicle types, ParkingSlot, ParkingTicket, and ParkingGarage.
- **Encapsulation:** State is protected through private setters and controlled methods.
- **Inheritance:** Car, Motorcycle, and Truck inherit from Vehicle.
- **Polymorphism:** Each vehicle overrides its hourly rate, minimum slot size, and type.
- **Abstraction:** Vehicle is an abstract base class.
- **Interface:** IParkingService defines the garage operations.
- **Collections:** List stores slots and completed tickets; Dictionary stores active tickets by license plate.
- **Exception Handling:** Invalid input and invalid operations are handled in the console application.
- **Enums:** VehicleType and SlotType represent fixed values.

## Class diagram

```mermaid
classDiagram
    class Vehicle {
        <<abstract>>
        +LicensePlate
        +Brand
        +Model
        +HourlyRate*
        +MinimumSlotType*
        +Type*
        +CalculateFee(duration)
    }

    class Car
    class Motorcycle
    class Truck

    Vehicle <|-- Car
    Vehicle <|-- Motorcycle
    Vehicle <|-- Truck

    class ParkingSlot {
        +SlotId
        +Type
        +IsAvailable
        +CanFit(vehicle)
        +Occupy()
        +Release()
    }

    class ParkingTicket {
        +Vehicle
        +Slot
        +EntryTime
        +ExitTime
        +Fee
        +Complete(exitTime)
    }

    class IParkingService {
        <<interface>>
        +ParkVehicle(vehicle)
        +ExitVehicle(licensePlate)
        +GetSlots()
        +GetActiveTickets()
    }

    class ParkingGarage {
        -slots
        -activeTickets
        -completedTickets
        +ParkVehicle(vehicle)
        +ExitVehicle(licensePlate)
    }

    IParkingService <|.. ParkingGarage
    ParkingGarage o-- ParkingSlot
    ParkingGarage o-- ParkingTicket
    ParkingTicket --> Vehicle
    ParkingTicket --> ParkingSlot
```
