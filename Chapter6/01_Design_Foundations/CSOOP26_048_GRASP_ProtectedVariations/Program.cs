// Original 2013 project: ED2_GRASP_ProtectedVariations.
// The Printer is protected from changes in the concrete print mechanism.

namespace CSOOP26.GRASP.ProtectedVariations;

internal interface IPrintDevice { void Print(string document); }
internal sealed class ConsolePrintDevice : IPrintDevice
{
    public void Print(string document) => Console.WriteLine($"Printing: {document}");
}

internal sealed class Printer(IPrintDevice device)
{
    public void Print(string document) => device.Print(document);
}

internal static class Program
{
    private static void Main()
    {
        new Printer(new ConsolePrintDevice()).Print("invoice.pdf");
    }
}
