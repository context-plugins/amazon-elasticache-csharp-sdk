using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record StopMigrationRequest
{
    /// <summary>
    /// The name of the serverless cache for which to stop the data sync.
    /// </summary>
    [JsonPropertyName("ServerlessCacheName")]
    public required string ServerlessCacheName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
