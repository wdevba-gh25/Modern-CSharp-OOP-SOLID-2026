namespace GenericInterfacesApp.StaticVirtualContracts;

internal readonly record struct DefaultLabeledTicket(int Number)
    : ITextFactoryWithLabel<DefaultLabeledTicket>
{
    public static DefaultLabeledTicket Create(string text)
    {
        return new DefaultLabeledTicket(int.Parse(text));
    }

    // TypeLabel is intentionally omitted, so the interface default is used.
}
