using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record DeleteUserGroupMessage
{
    /// <summary>
    /// The ID of the user group.
    /// </summary>
    [JsonPropertyName("UserGroupId")]
    public required string UserGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
