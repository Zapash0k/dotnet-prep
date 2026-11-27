namespace LogAnalyzer;

internal static class LogFetcher
{
    public static async Task<List<LogEntry>> FetchAsync(string service)
    {
        await Task.Delay(1000);
        return [new(service, "Error", 100)];
    }
}