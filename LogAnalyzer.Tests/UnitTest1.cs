namespace LogAnalyzer.Tests;
public class RequestCounterTests
{
    [Fact]
    public void Increment_FromManyThreads_CountsEverything()
    {
        using var counter = new RequestCounter();
        
        // ReSharper disable once AccessToDisposedClosure
        Parallel.For(0, 10000, _ => counter.Increment());

        Assert.Equal(10000, counter.Count);
    }
}
