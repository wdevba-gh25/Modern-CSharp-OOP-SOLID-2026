// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.CompositionOverInheritance;

internal abstract class InheritanceNotifier
{
    public void Notify(string message)
    {
        var formatted = Format(message);
        Deliver(formatted);
    }

    protected virtual string Format(string message) => message;
    protected abstract void Deliver(string message);
}

internal sealed class UppercaseEmailNotifier : InheritanceNotifier
{
    protected override string Format(string message) => message.ToUpperInvariant();
    protected override void Deliver(string message) => Console.WriteLine($"EMAIL: {message}");
}

internal interface IMessageFormatter
{
    string Format(string message);
}

internal interface INotificationChannel
{
    void Deliver(string message);
}

internal sealed class PlainFormatter : IMessageFormatter
{
    public string Format(string message) => message;
}

internal sealed class UppercaseFormatter : IMessageFormatter
{
    public string Format(string message) => message.ToUpperInvariant();
}

internal sealed class EmailChannel : INotificationChannel
{
    public void Deliver(string message) => Console.WriteLine($"EMAIL: {message}");
}

internal sealed class SmsChannel : INotificationChannel
{
    public void Deliver(string message) => Console.WriteLine($"SMS: {message}");
}

internal sealed class NotificationService
{
    private readonly IMessageFormatter _formatter;
    private readonly INotificationChannel _channel;

    public NotificationService(IMessageFormatter formatter, INotificationChannel channel)
    {
        _formatter = formatter;
        _channel = channel;
    }

    public void Notify(string message)
        => _channel.Deliver(_formatter.Format(message));
}

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=== inheritance fixes combinations in subclasses ===");
        InheritanceNotifier inherited = new UppercaseEmailNotifier();
        inherited.Notify("inheritance combination");

        Console.WriteLine("\n=== composition combines independent policies ===");
        var upperEmail = new NotificationService(new UppercaseFormatter(), new EmailChannel());
        var plainSms = new NotificationService(new PlainFormatter(), new SmsChannel());

        upperEmail.Notify("composed email");
        plainSms.Notify("composed sms");

        Console.WriteLine("Inheritance remains valid for a real substitutable family.");
        Console.WriteLine("Composition is usually safer when the goal is interchangeable behavior combinations.");
    }
}
