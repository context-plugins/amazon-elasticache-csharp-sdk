using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record GlobalReplicationGroupInfo
{
    /// <summary>
    /// The name of the Global datastore
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupId")]
    public string? GlobalReplicationGroupId { get; init; }

    /// <summary>
    /// The role of the replication group in a Global datastore. Can be primary or secondary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GlobalReplicationGroupMemberRole")]
    public string? GlobalReplicationGroupMemberRole { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
