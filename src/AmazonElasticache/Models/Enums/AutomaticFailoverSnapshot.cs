using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Indicates the status of automatic failover for the source Valkey or Redis OSS replication group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutomaticFailoverSnapshot>))]
public sealed class AutomaticFailoverSnapshot : OpenStringEnum<AutomaticFailoverSnapshot>
{
    private AutomaticFailoverSnapshot(string value) : base(value)
    {
    }

    public static readonly AutomaticFailoverSnapshot Enabled = new("enabled");

    public static readonly AutomaticFailoverSnapshot Disabled = new("disabled");

    public static readonly AutomaticFailoverSnapshot Enabling = new("enabling");

    public static readonly AutomaticFailoverSnapshot Disabling = new("disabling");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onEnabling,
        Func<TResult> onDisabling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Enabling => onEnabling(),
            _ when this == Disabling => onDisabling(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled,
        Action onDisabled,
        Action onEnabling,
        Action onDisabling,
        Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Enabling) onEnabling();
        else if (this == Disabling) onDisabling();
        else otherwise(Value);
    }
}
