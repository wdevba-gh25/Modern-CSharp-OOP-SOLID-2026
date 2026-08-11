using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.DefaultInterfaceMembers;

internal static class DefaultInterfaceMembersTour
{
    public static void Run()
    {
        TourHeader.Show("9", "MODERN EVOLUTION: DEFAULT MEMBERS AND PRIVATE HELPERS");

        LegacyProduct legacy = new("  keyboard  ");

        // DOES NOT COMPILE: LegacyProduct does not declare Describe() as an ordinary member.
        // legacy.Describe();

        IDescribable legacyContract = legacy;
        legacyContract.Describe();

        CustomProduct custom = new("Monitor");
        custom.Describe();

        IDescribable customContract = custom;
        customContract.Describe();

        Console.WriteLine("The class implementation is selected when it exists.");
    }
}
