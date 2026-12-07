using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record GlobalReplicationGroupMemberAmazonElastiCacheOperationsApi
{
    /// <summary>
    /// The replication group id of the Global datastore member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupId")]
    public string? ReplicationGroupId { get; init; }

    /// <summary>
    /// The Amazon region of the Global datastore member.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupRegion")]
    public string? ReplicationGroupRegion { get; init; }

    /// <summary>
    /// Indicates the role of the replication group, primary or secondary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Role")]
    public string? Role { get; init; }

    /// <summary>
    /// Indicates whether automatic failover is enabled for the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutomaticFailover")]
    public AutomaticFailoverGlobalReplicationGroupMember? AutomaticFailover { get; init; }

    /// <summary>
    /// The status of the membership of the replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
