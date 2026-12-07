using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record NodeGroupMember
{
    /// <summary>
    /// The ID of the cluster to which the node belongs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterId")]
    public string? CacheClusterId { get; init; }

    /// <summary>
    /// The ID of the node within its cluster. A node ID is a numeric identifier (0001, 0002, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeId")]
    public string? CacheNodeId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadEndpoint")]
    public Endpoint? ReadEndpoint { get; init; }

    /// <summary>
    /// The name of the Availability Zone in which the node is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredAvailabilityZone")]
    public string? PreferredAvailabilityZone { get; init; }

    /// <summary>
    /// The outpost ARN of the node group member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreferredOutpostArn")]
    public string? PreferredOutpostArn { get; init; }

    /// <summary>
    /// The role that is currently assigned to the node - primary or replica. This member is only applicable for Valkey or Redis OSS (cluster mode disabled) replication groups.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CurrentRole")]
    public string? CurrentRole { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
