using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The status of the service update
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceUpdateStatusServiceUpdate>))]
public sealed class ServiceUpdateStatusServiceUpdate : OpenStringEnum<ServiceUpdateStatusServiceUpdate>
{
    private ServiceUpdateStatusServiceUpdate(string value) : base(value)
    {
    }

    public static readonly ServiceUpdateStatusServiceUpdate Available = new("available");

    public static readonly ServiceUpdateStatusServiceUpdate Cancelled = new("cancelled");

    public static readonly ServiceUpdateStatusServiceUpdate Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onCancelled,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onCancelled, Action onExpired, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Cancelled) onCancelled();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
