using InterfaceJourneyApp.ConcreteTypeRejection;
using InterfaceJourneyApp.DefaultInterfaceMembers;
using InterfaceJourneyApp.ExplicitImplementation;
using InterfaceJourneyApp.FormalContract;
using InterfaceJourneyApp.InterfaceInheritance;
using InterfaceJourneyApp.SimilarPublicSurfaces;

namespace InterfaceJourneyApp;

// INVALID CASES
// -------------
// Uncomment only ONE case at a time.
// Build, read the complete error, understand the reason, and comment the case again.


// 1. TWO SIMILAR CLASSES ARE NOT INTERCHANGEABLE WITHOUT A CONTRACT.
// internal static class InvalidConcreteExchange
// {
//     public static void Run()
//     {
//         FileContainerNoContract file = new();
//         ConcreteOnlyProcessor.Process(file);
//     }
// }


// 2. AN INTERFACE CANNOT BE INSTANTIATED.
// internal static class InvalidInterfaceInstantiation
// {
//     public static void Run()
//     {
//         IContainer container = new IContainer();
//     }
// }


// 3. A CLASS MUST SATISFY ALL REQUIRED MEMBERS.
// public sealed class IncompleteContainer : IContainer
// {
//     public void Put(int value)
//     {
//     }
//
//     // int Remove() is missing.
// }


// 4. NOT EVERY VEHICLE IS A FLYING VEHICLE.
// internal static class InvalidFlyingAssignment
// {
//     public static void Run()
//     {
//         IVehicle car = new Car();
//         IFlyingVehicle flyingCar = car;
//     }
// }


// 5. AN EXPLICIT IMPLEMENTATION IS INVOKED THROUGH THE INTERFACE.
// internal static class InvalidExplicitCall
// {
//     public static void Run()
//     {
//         Report report = new("Report");
//         report.Show();
//     }
// }


// 6. A DEFAULT MEMBER DOES NOT APPEAR AS AN ORDINARY CLASS MEMBER.
// internal static class InvalidDefaultCall
// {
//     public static void Run()
//     {
//         LegacyProduct product = new("Keyboard");
//         product.Describe();
//     }
// }
