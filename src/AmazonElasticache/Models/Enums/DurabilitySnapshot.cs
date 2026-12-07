using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The durability setting of the cluster when the snapshot was taken. When restoring from this snapshot, the cluster uses this durability setting unless overridden in the restore request. For more information, see Durability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurabilitySnapshot>))]
public sealed class DurabilitySnapshot : OpenStringEnum<DurabilitySnapshot>
{
    private DurabilitySnapshot(string value) : base(value)
    {
    }

    public static readonly DurabilitySnapshot Default = new("default");

    public static readonly DurabilitySnapshot Async = new("async");

    public static readonly DurabilitySnapshot Sync = new("sync");

    public static readonly DurabilitySnapshot Disabled = new("disabled");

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
