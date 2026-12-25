using Microsoft.Extensions.Logging;

namespace LoggingDemo;

public sealed class OrderProcessor(ILogger<OrderProcessor> logger, PaymentGateway payments)
{
    public void Run()
    {
        var orderId = 1001;
        var product = "Laptop";

        // 1. String interpolation: the values are baked into one string.
        //    No OrderId or Product field to search or filter on.
        logger.LogInformation($"Order {orderId} placed for {product}");

        // 2. Message template: same text, but OrderId and Product stay separate fields.
        logger.LogInformation("Order {OrderId} placed for {Product}", orderId, product);

        // 3. Source-generated: same fields as the template, with the template parsed at compile time.
        logger.OrderPlaced(orderId, product);

        // 4. Scope: every log inside it gets OrderId, without passing it to each call.
        using (logger.BeginScope(new Dictionary<string, object> { ["OrderId"] = orderId }))
        {
            logger.PaymentAuthorized(120.50m);
            payments.Authorize();
            logger.OrderShipped("DHL");
        }

        // 5. Below the configured level: nothing is written.
        logger.LogDebug("Cart contents: {ItemCount} items", 3);

        // 6. Redaction: Email is masked and CardNumber is erased,
        //    because their parameters are classified in Log.cs.
        logger.ReceiptSent(orderId, "jane@example.com", "4111111111111111");

        // 7. The trap: a plain LogInformation call has no classification,
        //    so the email is written as is, even with redaction enabled.
        logger.LogInformation("Receipt sent to {Email}", "jane@example.com");
    }
}
