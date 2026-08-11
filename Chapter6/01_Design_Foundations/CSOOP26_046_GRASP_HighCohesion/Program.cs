// Original 2013 project: ED2_GRASP_HighCohesionLowCoupling.
// Each class has a focused responsibility: provide, process, report, or coordinate.

namespace CSOOP26.GRASP.HighCohesion;

internal interface IDataProvider { IReadOnlyList<int> Read(); }
internal interface IDataProcessor { int Process(IReadOnlyList<int> values); }
internal interface IResultReporter { void Report(int result); }

internal sealed class InMemoryProvider : IDataProvider
{
    public IReadOnlyList<int> Read() => [1, 2, 3, 4];
}

internal sealed class SumProcessor : IDataProcessor
{
    public int Process(IReadOnlyList<int> values) => values.Sum();
}

internal sealed class ConsoleReporter : IResultReporter
{
    public void Report(int result) => Console.WriteLine($"Result: {result}");
}

internal sealed class Controller(IDataProvider provider, IDataProcessor processor, IResultReporter reporter)
{
    public void Run() => reporter.Report(processor.Process(provider.Read()));
}

internal static class Program
{
    private static void Main()
    {
        new Controller(new InMemoryProvider(), new SumProcessor(), new ConsoleReporter()).Run();
    }
}
