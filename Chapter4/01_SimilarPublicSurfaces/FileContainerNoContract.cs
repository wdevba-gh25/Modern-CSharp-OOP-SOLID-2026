namespace InterfaceJourneyApp.SimilarPublicSurfaces;

// Second implementation: persists each value as one line in a file.
// It exposes Put and Remove, but still does NOT declare a formal relationship
// with MemoryContainerNoContract.
public sealed class FileContainerNoContract
{
    private readonly string _path;

    public FileContainerNoContract()
    {
        _path = Path.Combine(Path.GetTempPath(), "cs-interface-ch5-no-contract.txt");
        File.WriteAllText(_path, string.Empty);
    }

    public void Put(int value)
    {
        File.AppendAllText(_path, value + Environment.NewLine);
    }

    public int Remove()
    {
        string[] lines = File.ReadAllLines(_path);

        if (lines.Length == 0)
        {
            throw new InvalidOperationException("The file container is empty.");
        }

        int value = int.Parse(lines[^1]);
        string[] remaining = new string[lines.Length - 1];

        if (remaining.Length > 0)
        {
            Array.Copy(lines, remaining, remaining.Length);
        }

        File.WriteAllLines(_path, remaining);
        return value;
    }

    public string DescribeStorage()
    {
        return "temporary text file";
    }

    public void Cleanup()
    {
        if (File.Exists(_path))
        {
            File.Delete(_path);
        }
    }
}
