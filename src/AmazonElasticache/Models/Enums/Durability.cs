using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies the durability setting for the replication group. When set to default, the service determines the effective durability based on the engine version, cluster mode, and other parameters. The resolved setting is reflected in the EffectiveDurability property of the replication group. For more information, see Durability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Durability>))]
public sealed class Durability : OpenStringEnum<Durability>
{
    private Durability(string value) : base(value)
    {
    }

    public static readonly Durability Default = new("default");

    public static readonly Durability Async = new("async");

    public static readonly Durability Sync = new("sync");

    public static readonly Durability Disabled = new("disabled");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onAsync,
        Func<TResult> onSync,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Async => onAsync(),
            _ when this == Sync => onSync(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onAsync, Action onSync, Action onDisabled, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Async) onAsync();
        else if (this == Sync) onSync();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
