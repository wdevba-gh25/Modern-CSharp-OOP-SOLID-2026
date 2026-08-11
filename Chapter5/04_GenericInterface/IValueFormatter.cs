namespace GenericInterfacesApp.GenericInterface;

// T is part of the contract: this formatter accepts exactly values of type T.
internal interface IValueFormatter<T>
{
    string Format(T value);
}
