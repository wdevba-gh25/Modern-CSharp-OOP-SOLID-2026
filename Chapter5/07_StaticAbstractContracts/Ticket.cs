namespace GenericInterfacesApp.StaticAbstractContracts;

internal readonly record struct Ticket(int Number) : ITextFactory<Ticket>
{
    public static Ticket Create(string text)
    {
        return new Ticket(int.Parse(text));
    }
}
