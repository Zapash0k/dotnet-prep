using System.Diagnostics; 

var logs = new List<LogEntry>
{
    new("Auth",    "Info",  120),
    new("Auth",    "Error", 450),
    new("Payment", "Info",  300),
    new("Payment", "Error", 900),
    new("Payment", "Error", 700),
    new("Search",  "Info",   80),
};

Console.WriteLine(logs.Count);
// 1.1 Count of errors for each service
var errorCount = logs.Where(l => l.Level == "Error")
    .GroupBy(l => l.Service)
    .Select(g => new { Service = g.Key, Count = g.Count() })
    .ToList();

foreach (var c in errorCount)
{
    Console.WriteLine($"{c.Service}: {c.Count}");
}

Console.WriteLine($"\n");

// 1.2 Average duration for each service
var averageDurationMs = logs
    .GroupBy(l => l.Service)
    .Select(g => new { Service = g.Key, DurationMs = g.Average(l => l.DurationMs) });

foreach (var c in averageDurationMs)
{
    Console.WriteLine($"{c.Service}: {c.DurationMs:0.0}");
}

Console.WriteLine($"\n");

// 1.3 Service with most errors
var mostErrors = errorCount.OrderByDescending(x => x.Count).First();
Console.WriteLine($"{mostErrors.Service}: {mostErrors.Count}");

Console.WriteLine($"\n");

// 1.4 Dictionary
var recordCountByService = logs
    .GroupBy(l => l.Service)
    .ToDictionary(g => g.Key, g => g.Count());

foreach (var c in recordCountByService)
{
    Console.WriteLine($"{c.Key}: {c.Value}");
}

Console.WriteLine($"\n");


// 2.0 async and parallelism
var sw = Stopwatch.StartNew();

var authTask = FetchLogsAsync("Auth");
var paymentTask = FetchLogsAsync("Payment");
var searchTask = FetchLogsAsync("Search");

var results = await Task.WhenAll(authTask, paymentTask, searchTask);

sw.Stop();

Console.WriteLine($"Entries: {results.Sum(l => l.Count)}");
Console.WriteLine($"Time: {sw.ElapsedMilliseconds} мс");


// 3.0 IDisposable and Threads
using (var counter = new RequestCounter())
{
    Parallel.For(0, 10000, _ => counter.Increment());
}

static async Task<List<LogEntry>> FetchLogsAsync(string service)
{
    await Task.Delay(1000);
    return new List<LogEntry> { new(service, "Error", 100) };
}

record LogEntry(string Service, string Level, int DurationMs);

class RequestCounter : IDisposable
{
    private int _count;
    
    private readonly object _lock = new();
    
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