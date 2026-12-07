using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionDisassociateGlobalReplicationGroupRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DisassociateGlobalReplicationGroup";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2015-02-02";

    /// <summary>
    /// The name of the Global datastore
    /// </summary>
    [JsonPropertyName("GlobalReplicationGroupId")]
    public required string GlobalReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the secondary cluster you wish to remove from the Global datastore
    /// </summary>
    [JsonPropertyName("ReplicationGroupId")]
    public required string ReplicationGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon region of secondary cluster you wish to remove from the Global datastore
    /// </summary>
    [JsonPropertyName("ReplicationGroupRegion")]
    public required string ReplicationGroupRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
