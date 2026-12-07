using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record CacheNode
{
    /// <summary>
    /// The cache node identifier. A node ID is a numeric identifier (0001, 0002, etc.). The combination of cluster ID and node ID uniquely identifies every cache node used in a customer's Amazon account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeId")]
    public string? CacheNodeId { get; init; }

    /// <summary>
    /// The current state of this cache node, one of the following values: available, creating, rebooting, or deleting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeStatus")]
    public string? CacheNodeStatus { get; init; }

    /// <summary>
    /// The date and time when the cache node was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeCreateTime")]
    public DateTimeOffset? CacheNodeCreateTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Endpoint")]
    public Endpoint? Endpoint { get; init; }

    /// <summary>
    /// The status of the parameter group applied to this cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterGroupStatus")]
    public string? ParameterGroupStatus { get; init; }

    /// <summary>
    /// The ID of the primary node to which this read replica node is synchronized. If this field is empty, this node is not associated with a primary cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceCacheNodeId")]
    public string? SourceCacheNodeId { get; init; }

    /// <summary>
    /// The Availability Zone where this node was created and now resides.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerAvailabilityZone")]
    public string? CustomerAvailabilityZone { get; init; }

    /// <summary>
    /// The customer outpost ARN of the cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOutpostArn")]
    public string? CustomerOutpostArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
