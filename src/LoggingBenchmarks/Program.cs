using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.Extensions.Logging;

BenchmarkRunner.Run<LoggingBenchmarks>();

// Measures the cost of a log call when its level is disabled,
// which is what happens to most Debug and Information logs in production.
[MemoryDiagnoser]
public class LoggingBenchmarks
{
    private readonly ILogger _logger = LoggerFactory
        .Create(builder => builder.SetMinimumLevel(LogLevel.Warning))
        .CreateLogger("Benchmarks");

    private readonly int _orderId = 1001;
    private readonly string _product = "Laptop";

    [Benchmark(Baseline = true)]
    public void Interpolation() => _logger.LogInformation($"Order {_orderId} placed for {_product}");

    [Benchmark]
    public void Template() => _logger.LogInformation("Order {OrderId} placed for {Product}", _orderId, _product);

    [Benchmark]
    public void SourceGenerated() => _logger.OrderPlaced(_orderId, _product);
}

public static partial class Log
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Order {OrderId} placed for {Product}")]
    public static partial void OrderPlaced(this ILogger logger, int orderId, string product);
}
