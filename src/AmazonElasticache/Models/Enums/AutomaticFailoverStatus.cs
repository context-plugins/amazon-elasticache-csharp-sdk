using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Indicates the status of automatic failover for this Valkey or Redis OSS replication group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutomaticFailoverStatus>))]
public sealed class AutomaticFailoverStatus : OpenStringEnum<AutomaticFailoverStatus>
{
    private AutomaticFailoverStatus(string value) : base(value)
    {
    }

    public static readonly AutomaticFailoverStatus Enabled = new("enabled");

    public static readonly AutomaticFailoverStatus Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
