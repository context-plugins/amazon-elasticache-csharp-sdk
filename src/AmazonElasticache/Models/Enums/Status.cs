using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Returns the log delivery configuration status. Values are one of enabling | disabling | modifying | active | error
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Active = new("active");

    public static readonly Status Enabling = new("enabling");

    public static readonly Status Modifying = new("modifying");

    public static readonly Status Disabling = new("disabling");

    public static readonly Status Error = new("error");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onEnabling,
        Func<TResult> onModifying,
        Func<TResult> onDisabling,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Enabling => onEnabling(),
            _ when this == Modifying => onModifying(),
            _ when this == Disabling => onDisabling(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onEnabling,
        Action onModifying,
        Action onDisabling,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Enabling) onEnabling();
        else if (this == Modifying) onModifying();
        else if (this == Disabling) onDisabling();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
