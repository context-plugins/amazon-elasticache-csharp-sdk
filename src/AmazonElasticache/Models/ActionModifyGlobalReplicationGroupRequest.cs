using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionModifyGlobalReplicationGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyGlobalReplicationGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The name of the Global datastore
    /// </summary>
    [JsonPropertyName("GlobalReplicationGroupId")]
    public required string GlobalReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// This parameter causes the modifications in this request and any pending modifications to be applied, asynchronously and as soon as possible. Modifications to Global Replication Groups cannot be requested to be applied in PreferredMaintenceWindow.
    /// </summary>
    [JsonPropertyName("ApplyImmediately")]
    public required bool ApplyImmediately { get; init; }

    /// <summary>
    /// A valid cache node type that you want to scale this Global datastore to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// Modifies the engine listed in a global replication group message. The options are valkey, memcached or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The upgraded version of the cache engine to be run on the clusters in the Global datastore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The name of the cache parameter group to use with the Global datastore. It must be compatible with the major engine version used by the Global datastore.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroupName")]
    public string? CacheParameterGroupName { get; init; }

    /// <summary>
    /// A description of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupDescription")]
    public string? GlobalReplicationGroupDescription { get; init; }

    /// <summary>
    /// Determines whether a read replica is automatically promoted to read/write primary if the existing primary encounters a failure.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailoverEnabled")]
    public bool? AutomaticFailoverEnabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
