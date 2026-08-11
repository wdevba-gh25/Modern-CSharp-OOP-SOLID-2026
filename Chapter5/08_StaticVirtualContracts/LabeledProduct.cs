namespace GenericInterfacesApp.StaticVirtualContracts;

internal sealed record LabeledProduct(string Name)
    : ITextFactoryWithLabel<LabeledProduct>
{
    public static LabeledProduct Create(string text)
    {
        return new LabeledProduct(text.Trim());
    }

    // This implementation replaces the static virtual default.
    public static string TypeLabel => "PRODUCT";
}
