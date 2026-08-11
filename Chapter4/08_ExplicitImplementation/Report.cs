namespace InterfaceJourneyApp.ExplicitImplementation;

// Separates two Show members with the same signature through explicit implementation.
public sealed class Report : IUserDisplay, IAuditDisplay
{
    public Report(string title)
    {
        Title = title;
    }

    public string Title { get; }

    void IUserDisplay.Show()
    {
        Console.WriteLine($"User view: {Title}");
    }

    void IAuditDisplay.Show()
    {
        Console.WriteLine($"Audit view: {Title} / generated at {DateTime.UtcNow:O}");
    }

    public void ShowSummary()
    {
        Console.WriteLine($"Concrete public summary: {Title}");
    }
}
