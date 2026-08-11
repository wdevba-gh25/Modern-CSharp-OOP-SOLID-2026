namespace GenericInterfacesApp.StaticVirtualContracts;

internal interface ITextFactoryWithLabel<TSelf>
    where TSelf : ITextFactoryWithLabel<TSelf>
{
    static abstract TSelf Create(string text);

    // Implementing types may use this default or provide a more specific member.
    static virtual string TypeLabel => typeof(TSelf).Name;
}
