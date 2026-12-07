using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record DeleteCacheParameterGroupMessage
{
    /// <summary>
    /// The name of the cache parameter group to delete. The specified cache security group must not be associated with any clusters.
    /// </summary>
    [JsonPropertyName("CacheParameterGroupName")]
    public required string CacheParameterGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
