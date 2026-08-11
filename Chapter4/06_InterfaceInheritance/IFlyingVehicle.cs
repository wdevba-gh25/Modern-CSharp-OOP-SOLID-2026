namespace InterfaceJourneyApp.InterfaceInheritance;

// More specific contract: inherits IVehicle and adds flight capability.
// Every IFlyingVehicle also includes the IVehicle contract.
public interface IFlyingVehicle : IVehicle
{
    void TakeOff();
    void Land();
}
