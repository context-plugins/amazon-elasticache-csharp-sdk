using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionDeleteServerlessCacheSnapshotRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteServerlessCacheSnapshot";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2015-02-02";

    /// <summary>
    /// Idenfitier of the snapshot to be deleted. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonPropertyName("ServerlessCacheSnapshotName")]
    public required string ServerlessCacheSnapshotName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
