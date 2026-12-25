using Microsoft.Extensions.Compliance.Redaction;

namespace LoggingDemo;

// Replaces the whole value with a fixed number of stars,
// so the log does not reveal the length of the original value either.
public sealed class StarRedactor : Redactor
{
    private const string Stars = "****";

    public override int GetRedactedLength(ReadOnlySpan<char> input) => Stars.Length;

    public override int Redact(ReadOnlySpan<char> source, Span<char> destination)
    {
        Stars.CopyTo(destination);
        return Stars.Length;
    }
}
