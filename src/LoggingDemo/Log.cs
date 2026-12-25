using Microsoft.Extensions.Logging;

namespace LoggingDemo;

// The source generator writes these methods at compile time:
// the template is parsed during the build, and the level check happens before any work.
public static partial class Log
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "Order {OrderId} placed for {Product}")]
    public static partial void OrderPlaced(this ILogger logger, int orderId, string product);

    [LoggerMessage(EventId = 2, Level = LogLevel.Information, Message = "Payment of {Amount} authorized")]
    public static partial void PaymentAuthorized(this ILogger logger, decimal amount);

    [LoggerMessage(EventId = 3, Level = LogLevel.Information, Message = "Order shipped with {Carrier}")]
    public static partial void OrderShipped(this ILogger logger, string carrier);

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "Calling payment provider")]
    public static partial void CallingProvider(this ILogger logger);

    [LoggerMessage(EventId = 5, Level = LogLevel.Warning, Message = "Payment provider responded in {ElapsedMs} ms")]
    public static partial void SlowProvider(this ILogger logger, int elapsedMs);

    // The attributes classify the values; the redactors are configured in Program.cs.
    [LoggerMessage(EventId = 6, Level = LogLevel.Information, Message = "Receipt for order {OrderId} sent to {Email}, card {CardNumber}")]
    public static partial void ReceiptSent(
        this ILogger logger,
        int orderId,
        [PersonalData] string email,
        [PaymentData] string cardNumber);
}
