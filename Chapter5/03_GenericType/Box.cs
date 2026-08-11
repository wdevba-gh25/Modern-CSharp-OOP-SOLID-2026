namespace GenericInterfacesApp.GenericType;

// T determines the type stored by each constructed Box<T> type.
internal sealed class Box<T>
{
    public Box(T value)
    {
        Value = value;
    }

    public T Value { get; }
}
