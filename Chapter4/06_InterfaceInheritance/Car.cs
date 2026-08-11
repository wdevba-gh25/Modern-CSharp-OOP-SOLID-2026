namespace InterfaceJourneyApp.InterfaceInheritance;

// Car satisfies IVehicle, but does not promise the operations of IFlyingVehicle.
public sealed class Car : IVehicle
{
    public void Accelerate(int kilometersPerHour)
    {
        Console.WriteLine($"Car accelerates to {kilometersPerHour} km/h.");
    }

    public void Brake()
    {
        Console.WriteLine("Car brakes.");
    }

    public void Turn(int degrees)
    {
        Console.WriteLine($"Car turns {degrees} degrees.");
    }
}
