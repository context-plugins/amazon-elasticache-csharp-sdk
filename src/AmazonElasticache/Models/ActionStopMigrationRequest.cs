using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionStopMigrationRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "StopMigration";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2015-02-02";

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
