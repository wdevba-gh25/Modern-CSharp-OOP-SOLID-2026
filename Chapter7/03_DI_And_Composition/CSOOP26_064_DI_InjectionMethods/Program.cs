// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.DI.InjectionMethods;

internal interface IMessageSender
{
    void Send(string message);
}

internal sealed class ConsoleMessageSender : IMessageSender
{
    public void Send(string message) => Console.WriteLine($"sent: {message}");
}

internal interface IAuditSink
{
    void Write(string message);
}

internal sealed class ConsoleAuditSink : IAuditSink
{
    public void Write(string message) => Console.WriteLine($"audit: {message}");
}

internal sealed class ConstructorInjectedService
{
    private readonly IMessageSender _sender;

    public ConstructorInjectedService(IMessageSender sender)
        => _sender = sender ?? throw new ArgumentNullException(nameof(sender));

    public void Execute() => _sender.Send("required dependency supplied by constructor");
}

internal sealed class PropertyInjectedService
{
    public IAuditSink? Audit { get; init; }

    public void Execute()
    {
        Console.WriteLine("property-injected service executed");
        Audit?.Write("optional audit dependency was present");
    }
}

internal sealed class RequiredPropertyService
{
    public required IMessageSender Sender { get; init; }

    public void Execute() => Sender.Send("required member initialized");
}

internal sealed class MethodInjectedService
{
    public void Execute(string message, IMessageSender sender)
        => sender.Send(message);
}

internal static class Program
{
    private static void Main()
    {
        var sender = new ConsoleMessageSender();

        new ConstructorInjectedService(sender).Execute();

        new PropertyInjectedService
        {
            Audit = new ConsoleAuditSink()
        }.Execute();

        new RequiredPropertyService
        {
            Sender = sender
        }.Execute();

        new MethodInjectedService().Execute("dependency needed for one operation", sender);

        Console.WriteLine("Constructor injection remains the default for mandatory operational dependencies.");
        Console.WriteLine("required helps initialization checking, but doesn't replace lifecycle design.");
    }
}
