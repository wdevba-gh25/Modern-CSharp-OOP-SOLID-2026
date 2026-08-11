// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.SOLID.InterfaceSegregation;

internal sealed record Document(string Text);
internal sealed record ScanResult(string Text);

internal interface IFatMachine
{
    void Print(Document document);
    ScanResult Scan();
    void SendFax(Document document, string destination);
}

internal sealed class LegacySimplePrinter : IFatMachine
{
    public void Print(Document document) => Console.WriteLine($"Printed: {document.Text}");

    public ScanResult Scan() => throw new NotSupportedException();

    public void SendFax(Document document, string destination)
        => throw new NotSupportedException();
}

internal interface IPrinter
{
    void Print(Document document);
}

internal interface IScanner
{
    ScanResult Scan();
}

internal interface IFaxSender
{
    void SendFax(Document document, string destination);
}

internal sealed class SimplePrinter : IPrinter
{
    public void Print(Document document) => Console.WriteLine($"Printed: {document.Text}");
}

internal sealed class OfficeMachine : IPrinter, IScanner, IFaxSender
{
    public void Print(Document document) => Console.WriteLine($"Office print: {document.Text}");
    public ScanResult Scan() => new("Scanned document");
    public void SendFax(Document document, string destination)
        => Console.WriteLine($"Faxed '{document.Text}' to {destination}");
}

internal sealed class PrintClient
{
    public void Run(IPrinter printer) => printer.Print(new Document("Contract"));
}

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=== fat contract ===");
        IFatMachine legacy = new LegacySimplePrinter();
        legacy.Print(new Document("Legacy"));
        try
        {
            legacy.Scan();
        }
        catch (NotSupportedException)
        {
            Console.WriteLine("The implementation was forced to promise an unsupported operation.");
        }

        Console.WriteLine("\n=== cohesive client-oriented contract ===");
        new PrintClient().Run(new SimplePrinter());

        var office = new OfficeMachine();
        ((IPrinter)office).Print(new Document("Report"));
        Console.WriteLine(((IScanner)office).Scan().Text);
        ((IFaxSender)office).SendFax(new Document("Invoice"), "+54-11-0000-0000");

        Console.WriteLine("ISP doesn't mean one interface per method; it means cohesive contracts for real clients.");
    }
}
