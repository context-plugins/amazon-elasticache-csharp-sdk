using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ServiceUpdateStatus>))]
public sealed class ServiceUpdateStatus : OpenStringEnum<ServiceUpdateStatus>
{
    private ServiceUpdateStatus(string value) : base(value)
    {
    }

    public static readonly ServiceUpdateStatus Available = new("available");

    public static readonly ServiceUpdateStatus Cancelled = new("cancelled");

    public static readonly ServiceUpdateStatus Expired = new("expired");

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
