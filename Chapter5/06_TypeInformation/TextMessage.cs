namespace GenericInterfacesApp.TypeInformation;

internal sealed record TextMessage(string Text) : IMessage
{
    public void Print()
    {
        Console.WriteLine($"Text: {Text}");
    }
}
