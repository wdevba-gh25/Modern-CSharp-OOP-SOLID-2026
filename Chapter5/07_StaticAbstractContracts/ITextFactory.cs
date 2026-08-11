namespace GenericInterfacesApp.StaticAbstractContracts;

// TSelf represents the implementing type itself.
internal interface ITextFactory<TSelf>
    where TSelf : ITextFactory<TSelf>
{
    // Every implementing type must provide this static operation.
    static abstract TSelf Create(string text);
}
