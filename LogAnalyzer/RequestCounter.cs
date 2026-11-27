namespace LogAnalyzer;

public class RequestCounter : IDisposable
{
    private int _count;
    
    public int Count => _count;

    public void Increment()
    {
        Interlocked.Increment(ref _count);
    }

    public void Dispose()
    {
        Console.WriteLine($"Final count: {_count}");
    }
}