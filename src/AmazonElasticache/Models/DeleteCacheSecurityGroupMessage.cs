using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record DeleteCacheSecurityGroupMessage
{
    /// <summary>
    /// The name of the cache security group to delete. You cannot delete the default security group.
    /// </summary>
    [JsonPropertyName("CacheSecurityGroupName")]
    public required string CacheSecurityGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
