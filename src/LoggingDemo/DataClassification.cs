using Microsoft.Extensions.Compliance.Classification;

namespace LoggingDemo;

// The kinds of sensitive data this app handles.
public static class AppData
{
    public static DataClassification Personal => new(nameof(AppData), nameof(Personal));
    public static DataClassification Payment => new(nameof(AppData), nameof(Payment));
}

// Attributes that mark log parameters with a classification.
public sealed class PersonalDataAttribute() : DataClassificationAttribute(AppData.Personal);

public sealed class PaymentDataAttribute() : DataClassificationAttribute(AppData.Payment);
