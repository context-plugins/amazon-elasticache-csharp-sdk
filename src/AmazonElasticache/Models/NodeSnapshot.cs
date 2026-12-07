using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record NodeSnapshot
{
    /// <summary>
    /// A unique identifier for the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterId")]
    public string? CacheClusterId { get; init; }

    /// <summary>
    /// A unique identifier for the source node group (shard).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupId")]
    public string? NodeGroupId { get; init; }

    /// <summary>
    /// The cache node identifier for the node in the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeId")]
    public string? CacheNodeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupConfiguration")]
    public NodeGroupConfiguration? NodeGroupConfiguration { get; init; }

    /// <summary>
    /// The size of the cache on the source cache node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSize")]
    public string? CacheSize { get; init; }

    /// <summary>
    /// The date and time when the cache node was created in the source cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeCreateTime")]
    public DateTimeOffset? CacheNodeCreateTime { get; init; }

    /// <summary>
    /// The date and time when the source node's metadata and cache data set was obtained for the snapshot.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SnapshotCreateTime")]
    public DateTimeOffset? SnapshotCreateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
