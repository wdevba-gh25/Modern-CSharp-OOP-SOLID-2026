// 2013 project: none. This DEFY challenge is independent of the Java-to-C# translation.
// Modernization: this is the real System.IDisposable contract. No finalizer is needed because no unmanaged handle is owned directly.

namespace DEFY.IDisposableDoneRight;

internal sealed class ReportBuffer : IDisposable
{
    private readonly MemoryStream _stream = new();
    private readonly StreamWriter _writer;
    private bool _disposed;

    public ReportBuffer() => _writer = new StreamWriter(_stream, System.Text.Encoding.UTF8, bufferSize: 1024, leaveOpen: true);

    public void WriteLine(string value)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _writer.WriteLine(value);
        _writer.Flush();
    }

    public string ReadAll()
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        _stream.Position = 0;
        using var reader = new StreamReader(_stream, System.Text.Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
        return reader.ReadToEnd();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _writer.Dispose();
        _stream.Dispose();
        _disposed = true;
    }
}

internal static class Program
{
    private static void Main()
    {
        using var report = new ReportBuffer();
        report.WriteLine("A managed disposable owner should dispose what it owns.");
        Console.WriteLine(report.ReadAll());
    }
}
