namespace InterfaceJourneyApp.InterfaceInheritance;

// Plane satisfies IFlyingVehicle and, through interface inheritance, also IVehicle.
public sealed class Plane : IFlyingVehicle
{
    public void Accelerate(int kilometersPerHour)
    {
        Console.WriteLine($"Plane accelerates to {kilometersPerHour} km/h.");
    }

    public void Brake()
    {
        Console.WriteLine("Plane applies wheel brakes.");
    }

    public void Turn(int degrees)
    {
        Console.WriteLine($"Plane changes heading by {degrees} degrees.");
    }

    public void TakeOff()
    {
        Console.WriteLine("Plane takes off.");
    }

    public void Land()
    {
        Console.WriteLine("Plane lands.");
    }
}
