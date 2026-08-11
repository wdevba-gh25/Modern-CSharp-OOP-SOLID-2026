namespace GenericInterfacesApp.Constraints;

internal sealed record NamedProduct(string Name, decimal Price) : INamed;
