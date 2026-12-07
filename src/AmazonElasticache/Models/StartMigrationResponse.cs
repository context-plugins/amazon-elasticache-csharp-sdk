using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record StartMigrationResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroup")]
    public ReplicationGroup? ReplicationGroup { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessCache")]
    public ServerlessCache? ServerlessCache { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
