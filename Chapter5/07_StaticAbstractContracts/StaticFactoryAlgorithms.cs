namespace GenericInterfacesApp.StaticAbstractContracts;

internal static class StaticFactoryAlgorithms
{
    public static T CreateFromText<T>(string text)
        where T : ITextFactory<T>
    {
        // The constraint makes T.Create(...) a compile-time valid call.
        return T.Create(text);
    }
}
