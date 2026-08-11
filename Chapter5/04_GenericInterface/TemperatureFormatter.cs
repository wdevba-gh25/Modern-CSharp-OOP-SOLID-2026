namespace GenericInterfacesApp.GenericInterface;

internal sealed class TemperatureFormatter : IValueFormatter<Temperature>
{
    public string Format(Temperature value)
    {
        return $"{value.Celsius:0.0} °C";
    }
}
