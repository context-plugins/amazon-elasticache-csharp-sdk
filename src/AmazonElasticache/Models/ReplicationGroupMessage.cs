using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ReplicationGroupMessage
{
    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// A list of replication groups. Each item in the list contains detailed information about one replication group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroups")]
    public IReadOnlyList<ReplicationGroup>? ReplicationGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ReplicationGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && ReplicationGroups.ValueEquals(other.ReplicationGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(ReplicationGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
