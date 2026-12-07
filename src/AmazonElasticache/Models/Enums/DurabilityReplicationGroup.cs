using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The durability setting of the replication group. For more information, see Durability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurabilityReplicationGroup>))]
public sealed class DurabilityReplicationGroup : OpenStringEnum<DurabilityReplicationGroup>
{
    private DurabilityReplicationGroup(string value) : base(value)
    {
    }

    public static readonly DurabilityReplicationGroup Default = new("default");

    public static readonly DurabilityReplicationGroup Async = new("async");

    public static readonly DurabilityReplicationGroup Sync = new("sync");

    public static readonly DurabilityReplicationGroup Disabled = new("disabled");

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
