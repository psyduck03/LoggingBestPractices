using Microsoft.Extensions.Logging;

namespace LoggingDemo;

// appsettings.json sets this category to Warning:
// the Information log below is filtered out, the Warning is written.
public sealed class PaymentGateway(ILogger<PaymentGateway> logger)
{
    public void Authorize()
    {
        logger.CallingProvider();
        logger.SlowProvider(2300);
    }
}
