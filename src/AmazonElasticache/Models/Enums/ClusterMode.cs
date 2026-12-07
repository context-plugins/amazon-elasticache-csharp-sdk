using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Enabled or Disabled. To modify cluster mode from Disabled to Enabled, you must first set the cluster mode to Compatible. Compatible mode allows your Valkey or Redis OSS clients to connect using both cluster mode enabled and cluster mode disabled. After you migrate all Valkey or Redis OSS clients to use cluster mode enabled, you can then complete cluster mode configuration and set the cluster mode to Enabled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClusterMode>))]
public sealed class ClusterMode : OpenStringEnum<ClusterMode>
{
    private ClusterMode(string value) : base(value)
    {
    }

    public static readonly ClusterMode Enabled = new("enabled");

    public static readonly ClusterMode Disabled = new("disabled");

    public static readonly ClusterMode Compatible = new("compatible");

    public TResult Match<TResult>(Func<TResult> onEnabled,
        Func<TResult> onDisabled,
        Func<TResult> onCompatible,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ when this == Compatible => onCompatible(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action onCompatible, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else if (this == Compatible) onCompatible();
        else otherwise(Value);
    }
}
