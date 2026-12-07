using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The severity of the service update
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceUpdateSeverity>))]
public sealed class ServiceUpdateSeverity : OpenStringEnum<ServiceUpdateSeverity>
{
    private ServiceUpdateSeverity(string value) : base(value)
    {
    }

    public static readonly ServiceUpdateSeverity Critical = new("critical");

    public static readonly ServiceUpdateSeverity Important = new("important");

    public static readonly ServiceUpdateSeverity Medium = new("medium");

    public static readonly ServiceUpdateSeverity Low = new("low");

    public TResult Match<TResult>(Func<TResult> onCritical,
        Func<TResult> onImportant,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Critical => onCritical(),
            _ when this == Important => onImportant(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onCritical, Action onImportant, Action onMedium, Action onLow, Action<string> otherwise)
    {
        if (this == Critical) onCritical();
        else if (this == Important) onImportant();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
