// 2013 project: none.
// V2 origin: added by the 2012-2016 -> C# 14 / .NET 10 reconciliation.
// Documentation: NEW TESTAMENT MODERN SOLID PRINCIPLES 2026.txt.

namespace CSOOP26.SOLID.LiskovSubstitution;

internal class LooseAccount
{
    public virtual decimal Balance { get; set; }

    public virtual void Withdraw(decimal amount) => Balance -= amount;
}

internal sealed class PremiumLooseAccount : LooseAccount
{
    public override void Withdraw(decimal amount) => Balance -= amount * 0.90m;
}

internal sealed class EncapsulatedBankAccount
{
    private decimal _balance;

    public EncapsulatedBankAccount(decimal initialBalance)
    {
        if (initialBalance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(initialBalance));
        }

        _balance = initialBalance;
    }

    public decimal Balance => _balance;

    public void Withdraw(decimal amount)
    {
        if (amount <= 0 || amount > _balance)
        {
            throw new InvalidOperationException("The withdrawal violates the account invariant.");
        }

        _balance -= amount;
    }
}

internal abstract class WritableStore
{
    public abstract void Save(string data);
}

internal sealed class FileStore : WritableStore
{
    public override void Save(string data) => Console.WriteLine($"Saved: {data}");
}

internal sealed class ReadOnlyStore : WritableStore
{
    public override void Save(string data)
        => throw new NotSupportedException("This store can't save.");
}

internal interface IReadStore
{
    string Read();
}

internal interface IWriteStore
{
    void Save(string data);
}

internal sealed class CorrectReadOnlyStore : IReadStore
{
    public string Read() => "read-only data";
}

internal static class Program
{
    private static void Main()
    {
        Console.WriteLine("=== polymorphic but poorly encapsulated ===");
        LooseAccount loose = new PremiumLooseAccount { Balance = 100m };
        loose.Withdraw(10m);
        loose.Balance = -1_000_000m;
        Console.WriteLine($"public setter allowed invalid balance={loose.Balance}");

        Console.WriteLine("\n=== well encapsulated without polymorphism ===");
        var safe = new EncapsulatedBankAccount(100m);
        safe.Withdraw(10m);
        Console.WriteLine($"protected balance={safe.Balance}");

        Console.WriteLine("\n=== polymorphic override that violates LSP ===");
        WritableStore store = new ReadOnlyStore();
        try
        {
            store.Save("important data");
        }
        catch (NotSupportedException exception)
        {
            Console.WriteLine(exception.Message);
        }

        Console.WriteLine("\n=== corrected contracts ===");
        IReadStore readable = new CorrectReadOnlyStore();
        Console.WriteLine(readable.Read());

        Console.WriteLine("virtual/override selected the method correctly; LSP judges the behavioral promise.");
    }
}
