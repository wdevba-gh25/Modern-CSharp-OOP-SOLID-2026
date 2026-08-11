namespace GenericInterfacesApp.TypeInformation;

internal sealed record NumberMessage(int Number) : IMessage
{
    public void Print()
    {
        Console.WriteLine($"Number: {Number}");
    }
}
