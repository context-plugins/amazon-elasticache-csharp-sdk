using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record CacheSubnetGroupMessage
{
    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// A list of cache subnet groups. Each element in the list contains detailed information about one group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroups")]
    public IReadOnlyList<CacheSubnetGroup>? CacheSubnetGroups { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacheSubnetGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && CacheSubnetGroups.ValueEquals(other.CacheSubnetGroups)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(CacheSubnetGroups);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
