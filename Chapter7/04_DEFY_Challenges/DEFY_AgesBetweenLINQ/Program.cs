// 2013 project: none. This DEFY challenge is independent of the Java-to-C# translation.
// Modernization: the original database dependency was unnecessary for the LINQ/age-range challenge.

namespace DEFY.AgesBetweenLINQ;

internal sealed record Person(string Name, DateOnly BirthDate);

internal static class AgeCalculator
{
    public static int GetAge(DateOnly birthDate, DateOnly onDate)
    {
        var age = onDate.Year - birthDate.Year;
        if (birthDate > onDate.AddYears(-age)) age--;
        return age;
    }
}

internal static class Program
{
    private static void Main()
    {
        var today = new DateOnly(2026, 7, 15);
        Person[] people =
        [
            new("Ada", new DateOnly(1990, 12, 10)),
            new("Grace", new DateOnly(1985, 5, 20)),
            new("Linus", new DateOnly(2000, 1, 1))
        ];

        var matches = people
        .Select(person => new { person.Name, Age = AgeCalculator.GetAge(person.BirthDate, today) })
        .Where(person => person.Age is >= 30 and <= 40)
        .OrderBy(person => person.Age);

        foreach (var person in matches) Console.WriteLine($"{person.Name}: {person.Age}");
    }
}
