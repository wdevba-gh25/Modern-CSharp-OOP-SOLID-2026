using InterfaceJourneyApp.Shared;

namespace InterfaceJourneyApp.ExplicitImplementation;

// Invokes each Show through the corresponding interface reference.
internal static class ExplicitImplementationTour
{
    public static void Run()
    {
        TourHeader.Show("8", "EXPLICIT IMPLEMENTATION");

        Report report = new("Quarterly operations");
        report.ShowSummary();

        IUserDisplay userView = report;
        IAuditDisplay auditView = report;

        userView.Show();
        auditView.Show();

        // DOES NOT COMPILE: Show is not an ordinary public member of Report.
        // report.Show();
    }
}
