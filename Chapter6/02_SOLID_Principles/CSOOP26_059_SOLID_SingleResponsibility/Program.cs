// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.SOLID.SingleResponsibility;

internal sealed record OrderLine(string Product, decimal Price);
internal sealed record OrderReport(IReadOnlyList<OrderLine> Lines);

internal sealed class LegacyOrderReportService
{
    public void GenerateAndPrint(IReadOnlyList<OrderLine> lines)
    {
        var total = lines.Sum(line => line.Price);
        var text = $"Legacy report total: {total:C}";
        Console.WriteLine(text);
    }
}

internal sealed class OrderReportCalculator
{
    public decimal CalculateTotal(OrderReport report)
        => report.Lines.Sum(line => line.Price);
}

internal sealed class OrderReportFormatter
{
    public string Format(OrderReport report, decimal total)
        => $"Items={report.Lines.Count}; Total={total:C}";
}

internal interface IReportWriter
{
    void Write(string report);
}

internal sealed class ConsoleReportWriter : IReportWriter
{
    public void Write(string report) => Console.WriteLine(report);
}

internal sealed class ReportApplicationService
{
    private readonly OrderReportCalculator _calculator;
    private readonly OrderReportFormatter _formatter;
    private readonly IReportWriter _writer;

    public ReportApplicationService(
        OrderReportCalculator calculator,
        OrderReportFormatter formatter,
        IReportWriter writer)
    {
        _calculator = calculator;
        _formatter = formatter;
        _writer = writer;
    }

    public void Generate(OrderReport report)
    {
        var total = _calculator.CalculateTotal(report);
        var text = _formatter.Format(report, total);
        _writer.Write(text);
    }
}

internal static class Program
{
    private static void Main()
    {
        OrderLine[] lines = [new("Book", 30m), new("Course", 70m)];

        Console.WriteLine("=== mixed responsibilities ===");
        new LegacyOrderReportService().GenerateAndPrint(lines);

        Console.WriteLine("\n=== cohesive collaborators ===");
        var service = new ReportApplicationService(
            new OrderReportCalculator(),
            new OrderReportFormatter(),
            new ConsoleReportWriter());

        service.Generate(new OrderReport(lines));
        Console.WriteLine("The application service coordinates one use case; collaborators isolate independent policies.");
    }
}
