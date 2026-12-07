using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Indicates whether automatic failover is enabled for the replication group.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi>))]
public sealed class AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi : OpenStringEnum<AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi>
{
    private AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi(string value) : base(value)
    {
    }

    public static readonly AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi Enabled = new("enabled");

    public static readonly AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi Disabled = new("disabled");

    public static readonly AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi Enabling = new("enabling");

    public static readonly AutomaticFailoverAmazonElastiCacheGlobalReplicationGroupApi Disabling = new("disabling");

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
