namespace InterfaceJourneyApp.InterfaceInheritance;

// General contract for the vehicles used in this example.
public interface IVehicle
{
    void Accelerate(int kilometersPerHour);
    void Brake();
    void Turn(int degrees);
}
