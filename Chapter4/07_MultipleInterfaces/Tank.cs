using InterfaceJourneyApp.InterfaceInheritance;

namespace InterfaceJourneyApp.MultipleInterfaces;

// One concrete type satisfies the independent IVehicle and IWeapon contracts.
public sealed class Tank : IVehicle, IWeapon
{
    public void Accelerate(int kilometersPerHour)
    {
        Console.WriteLine($"Tank advances at {kilometersPerHour} km/h.");
    }

    public void Brake()
    {
        Console.WriteLine("Tank stops.");
    }

    public void Turn(int degrees)
    {
        Console.WriteLine($"Tank turns {degrees} degrees.");
    }

    public void Aim()
    {
        Console.WriteLine("Tank aims its main weapon.");
    }

    public void Fire()
    {
        Console.WriteLine("Tank fires its main weapon.");
    }
}
