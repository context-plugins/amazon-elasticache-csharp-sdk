using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionBatchApplyUpdateActionRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "BatchApplyUpdateAction";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The replication group IDs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupIds")]
    public IReadOnlyList<string>? ReplicationGroupIds { get; init; }

    /// <summary>
    /// The cache cluster IDs
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterIds")]
    public IReadOnlyList<string>? CacheClusterIds { get; init; }

    /// <summary>
    /// The unique ID of the service update
    /// </summary>
    [JsonPropertyName("ServiceUpdateName")]
    public required string ServiceUpdateName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionBatchApplyUpdateActionRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ReplicationGroupIds.ValueEquals(other.ReplicationGroupIds)
            && CacheClusterIds.ValueEquals(other.CacheClusterIds)
            && ServiceUpdateName.ValueEquals(other.ServiceUpdateName)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ReplicationGroupIds);
        hash.AddValue(CacheClusterIds);
        hash.AddValue(ServiceUpdateName);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
