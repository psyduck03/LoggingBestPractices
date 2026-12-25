# Logging best practices in .NET

Two small .NET 10 projects:

- **LoggingDemo** writes JSON logs, so you can see what each style actually produces.
- **LoggingBenchmarks** measures the cost of a log call whose level is disabled.

## What the demo shows

1. String interpolation vs message templates
2. The `[LoggerMessage]` source generator
3. `BeginScope` adding `OrderId` to every log inside it
4. Category-level filtering from `appsettings.json` (`LoggingDemo.PaymentGateway` is set to `Warning`)
5. A `Debug` log that is never written
6. Redaction of sensitive data: `Email` is masked, `CardNumber` is erased
7. The trap: the same email in a plain `LogInformation` call is **not** redacted

## How redaction works here

- `DataClassification.cs` defines two kinds of sensitive data and an attribute for each.
- `Log.cs` marks the `[LoggerMessage]` parameters with those attributes.
- `Program.cs` calls `EnableRedaction()` and maps `Personal` to `StarRedactor`.
- `Payment` has no redactor on purpose. Classified data without a redactor is erased by default.

Redaction only sees classified parameters, so sensitive values must go through `[LoggerMessage]` methods.

## Run

```bash
dotnet run --project src/LoggingDemo
dotnet run -c Release --project src/LoggingBenchmarks
```

Benchmarks must run in Release. They take a few minutes.
