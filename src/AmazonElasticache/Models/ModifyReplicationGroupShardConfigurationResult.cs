using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ModifyReplicationGroupShardConfigurationResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroup")]
    public ReplicationGroupAmazonElastiCacheOperationsApi? ReplicationGroup { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
