# dotnet-interview-prep

Hands-on exercises for preparing for a .NET technical interview.

## What's inside

- LINQ: `GroupBy`, `Average`, `ToDictionary`, deferred execution
- Async: `Task.WhenAll`, timing with `Stopwatch`
- Threading: race conditions, `lock`, `Interlocked`
- `IDisposable` and `using`
- Unit tests: xUnit

## Project structure

- `LogAnalyzer`: console app (log statistics, parallel log fetching, thread-safe request counter)
- `LogAnalyzer.Tests`: unit tests for `RequestCounter`

## Getting started

Requires the [.NET SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project LogAnalyzer
dotnet test
```

## Roadmap

More topics will be added to this repository: Streams, File API, Reflection, serialization.