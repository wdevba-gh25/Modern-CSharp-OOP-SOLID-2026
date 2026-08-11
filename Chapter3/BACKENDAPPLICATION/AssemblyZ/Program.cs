using AssemblyX;

namespace AssemblyZ;

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("CS_NC_AM_V1 — BACKENDAPPLICATION");
        Console.WriteLine("Access modifiers applied to nested classes\n");

        AssemblyXRunner.Run();
        AssemblyZRunner.Run();
    }
}
