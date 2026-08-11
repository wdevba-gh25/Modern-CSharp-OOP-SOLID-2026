using InterfaceJourneyApp.InterfaceInheritance;
using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.MultipleInterfaces;

// Demonstrates two interface variables that reference the same Tank object.
internal static class MultipleInterfacesTour
{
    public static void Run()
    {
        TourHeader.Show("7", "MULTIPLE INDEPENDENT INTERFACES");

        DefensiveTurret turret = new();
        IWeapon turretAsWeapon = turret;
        turretAsWeapon.Aim();
        turretAsWeapon.Fire();

        Tank tank = new();
        IVehicle tankAsVehicle = tank;
        IWeapon tankAsWeapon = tank;

        tankAsVehicle.Accelerate(35);
        tankAsVehicle.Turn(20);
        tankAsWeapon.Aim();
        tankAsWeapon.Fire();
        tankAsVehicle.Brake();

        Console.WriteLine($"Vehicle view runtime type: {tankAsVehicle.GetType().Name}");
        Console.WriteLine($"Weapon view runtime type:  {tankAsWeapon.GetType().Name}");
        Console.WriteLine("Both references point to the same Tank object.");
    }
}
