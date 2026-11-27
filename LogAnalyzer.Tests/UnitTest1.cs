using LogAnalyzer;

public class RequestCounterTests
{
    [Fact]
    public void Increment_FromManyThreads_CountsEverything()
    {
        using var counter = new RequestCounter();

        Parallel.For(0, 10000, _ => counter.Increment());

        Assert.Equal(10000, counter.Count);
    }
}
