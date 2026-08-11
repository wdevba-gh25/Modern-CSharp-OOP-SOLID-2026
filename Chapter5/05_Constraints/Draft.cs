namespace GenericInterfacesApp.Constraints;

internal sealed class Draft
{
    // This public parameterless constructor satisfies where T : new().
    public Draft()
    {
    }

    public string Title { get; set; } = "Untitled";
}
