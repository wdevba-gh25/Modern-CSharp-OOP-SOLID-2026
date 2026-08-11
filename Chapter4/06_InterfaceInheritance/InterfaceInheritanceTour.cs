using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.InterfaceInheritance;

// Demonstrates the valid direction between IVehicle and IFlyingVehicle.
internal static class InterfaceInheritanceTour
{
    public static void Run()
    {
        TourHeader.Show("6", "INTERFACE INHERITANCE");

        IVehicle car = new Car();
        IFlyingVehicle plane = new Plane();

        Drive(car);
        Drive(plane);
        PrepareForFlight(plane);

        IVehicle planeViewedAsVehicle = plane;
        Console.WriteLine($"Plane viewed as IVehicle is still: {planeViewedAsVehicle.GetType().Name}");

        // DOES NOT COMPILE: not every IVehicle promises to be an IFlyingVehicle.
        // IFlyingVehicle flyingCar = car;
    }

    private static void Drive(IVehicle vehicle)
    {
        vehicle.Accelerate(60);
        vehicle.Turn(15);
        vehicle.Brake();
    }

    private static void PrepareForFlight(IFlyingVehicle vehicle)
    {
        vehicle.Accelerate(180);
        vehicle.TakeOff();
        vehicle.Land();
    }
}
