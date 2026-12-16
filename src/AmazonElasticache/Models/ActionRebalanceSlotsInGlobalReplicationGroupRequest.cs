using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionRebalanceSlotsInGlobalReplicationGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "RebalanceSlotsInGlobalReplicationGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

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
    /// If True, redistribution is applied immediately.
    /// </summary>
    [JsonPropertyName("ApplyImmediately")]
    public required bool ApplyImmediately { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
