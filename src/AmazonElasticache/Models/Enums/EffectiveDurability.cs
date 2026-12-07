using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The effective durability of the replication group. When Durability is set to default, the service resolves the actual durability based on the engine version, cluster mode, and other parameters. This field reflects the resolved value. For more information, see Configuring Durability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EffectiveDurability>))]
public sealed class EffectiveDurability : OpenStringEnum<EffectiveDurability>
{
    private EffectiveDurability(string value) : base(value)
    {
    }

    public static readonly EffectiveDurability Async = new("async");

    public static readonly EffectiveDurability Sync = new("sync");

    public static readonly EffectiveDurability Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onAsync,
        Func<TResult> onSync,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Async => onAsync(),
            _ when this == Sync => onSync(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onAsync, Action onSync, Action onDisabled, Action<string> otherwise)
    {
        if (this == Async) onAsync();
        else if (this == Sync) onSync();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
