using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record NodeGroupMemberUpdateStatus
{
    /// <summary>
    /// The cache cluster ID
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterId")]
    public string? CacheClusterId { get; init; }

    /// <summary>
    /// The node ID of the cache cluster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeId")]
    public string? CacheNodeId { get; init; }

    /// <summary>
    /// The update status of the node
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeUpdateStatus")]
    public NodeUpdateStatus? NodeUpdateStatus { get; init; }

    /// <summary>
    /// The deletion date of the node
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeDeletionDate")]
    public DateTimeOffset? NodeDeletionDate { get; init; }

    /// <summary>
    /// The start date of the update for a node
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeUpdateStartDate")]
    public DateTimeOffset? NodeUpdateStartDate { get; init; }

    /// <summary>
    /// The end date of the update for a node
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeUpdateEndDate")]
    public DateTimeOffset? NodeUpdateEndDate { get; init; }

    /// <summary>
    /// Reflects whether the update was initiated by the customer or automatically applied
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeUpdateInitiatedBy")]
    public NodeUpdateInitiatedBy? NodeUpdateInitiatedBy { get; init; }

    /// <summary>
    /// The date when the update is triggered
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeUpdateInitiatedDate")]
    public DateTimeOffset? NodeUpdateInitiatedDate { get; init; }

    /// <summary>
    /// The date when the NodeUpdateStatus was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeUpdateStatusModifiedDate")]
    public DateTimeOffset? NodeUpdateStatusModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
