namespace InterfaceJourneyApp.DefaultInterfaceMembers;

// This class does not declare Describe().
// It uses the default body through an IDescribable reference.
public sealed class LegacyProduct : IDescribable
{
    public LegacyProduct(string name)
    {
        Name = name;
    }

    public string Name { get; }
}
