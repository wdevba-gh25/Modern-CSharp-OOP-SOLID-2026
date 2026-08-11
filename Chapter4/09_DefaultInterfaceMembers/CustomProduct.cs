namespace InterfaceJourneyApp.DefaultInterfaceMembers;

// This class provides a more specific implementation.
public sealed class CustomProduct : IDescribable
{
    public CustomProduct(string name)
    {
        Name = name;
    }

    public string Name { get; }

    public void Describe()
    {
        Console.WriteLine($"Custom product description: {Name}");
    }
}
