using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies the durability setting for the replication group. Use this parameter to change the durability mode of an existing replication group, for example from sync to async or vice versa. For more information, see Durability.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DurabilityVariantXgnqjm>))]
public sealed class DurabilityVariantXgnqjm : OpenStringEnum<DurabilityVariantXgnqjm>
{
    private DurabilityVariantXgnqjm(string value) : base(value)
    {
    }

    public static readonly DurabilityVariantXgnqjm Default = new("default");

    public static readonly DurabilityVariantXgnqjm Async = new("async");

    public static readonly DurabilityVariantXgnqjm Sync = new("sync");

    public static readonly DurabilityVariantXgnqjm Disabled = new("disabled");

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
