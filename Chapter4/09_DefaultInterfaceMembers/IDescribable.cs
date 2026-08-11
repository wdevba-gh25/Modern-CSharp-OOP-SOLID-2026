namespace InterfaceJourneyApp.DefaultInterfaceMembers;

// Modern C# allows a default implementation.
// Private helpers organize that body without expanding the public contract.
public interface IDescribable
{
    string Name { get; }

    public void Describe()
    {
        Console.WriteLine(BuildDescription());
    }

    private string BuildDescription()
    {
        return $"Default description: {Normalize(Name)}";
    }

    private static string Normalize(string value)
    {
        return value.Trim().ToUpperInvariant();
    }
}
