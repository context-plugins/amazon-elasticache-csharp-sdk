using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionDeleteCacheSubnetGroupRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteCacheSubnetGroup";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2015-02-02";

    /// <summary>
    /// The name of the cache subnet group to delete. Constraints: Must contain no more than 255 alphanumeric characters or hyphens.
    /// </summary>
    [JsonPropertyName("CacheSubnetGroupName")]
    public required string CacheSubnetGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
