namespace GenericInterfacesApp.StaticAbstractContracts;

internal sealed record Product(string Name) : ITextFactory<Product>
{
    public static Product Create(string text)
    {
        return new Product(text.Trim());
    }
}
