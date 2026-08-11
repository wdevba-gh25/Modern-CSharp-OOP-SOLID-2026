namespace InterfaceJourneyApp.MultipleInterfaces;

// Implements IWeapon without participating in the IVehicle contract.
public sealed class DefensiveTurret : IWeapon
{
    public void Aim()
    {
        Console.WriteLine("Defensive turret aims.");
    }

    public void Fire()
    {
        Console.WriteLine("Defensive turret fires.");
    }
}
