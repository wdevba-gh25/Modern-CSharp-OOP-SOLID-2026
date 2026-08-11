// Original 2013 project: ED2_ANEXO_Delegates.
// Historical C# annex reference: delegates.
// V2 bridge: delegates express the contract of one callable operation and can implement Strategy or callbacks.

namespace CSOOP26.Delegates;

internal delegate void MessageHandler(string message);

internal static class MessageOperations
{
    public static void WriteUpper(string message) => Console.WriteLine(message.ToUpperInvariant());
    public static int CountCharacters(string message) => message.Length;
}

internal static class CallbackRunner
{
    public static void Execute(string value, Action<string> callback)
    {
        Console.WriteLine("work executed");
        callback(value);
    }
}

internal static class Program
{
    private static void Main()
    {
        MessageHandler legacy = MessageOperations.WriteUpper;
        legacy += message => Console.WriteLine($"Length from lambda: {message.Length}");
        legacy("Delegates");

        Action<string> action = Console.WriteLine;
        Func<string, int> function = MessageOperations.CountCharacters;
        var sample = "Modern delegate types";
        action($"Func result: {function(sample)}");

        CallbackRunner.Execute("callback result", result => Console.WriteLine($"callback received: {result}"));
        Console.WriteLine("Continue with CSOOP26_060_SOLID_OpenClosed for delegate-based Strategy.");
    }
}
