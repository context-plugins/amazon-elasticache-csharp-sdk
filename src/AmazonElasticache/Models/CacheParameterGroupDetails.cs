using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record CacheParameterGroupDetails
{
    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// A list of Parameter instances.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Parameters")]
    public IReadOnlyList<Parameter>? Parameters { get; init; }

    /// <summary>
    /// A list of parameters specific to a particular cache node type. Each element in the list contains detailed information about one parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeTypeSpecificParameters")]
    public IReadOnlyList<CacheNodeTypeSpecificParameter>? CacheNodeTypeSpecificParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacheParameterGroupDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Marker.ValueEquals(other.Marker)
            && Parameters.ValueEquals(other.Parameters)
            && CacheNodeTypeSpecificParameters.ValueEquals(other.CacheNodeTypeSpecificParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Marker);
        hash.AddValue(Parameters);
        hash.AddValue(CacheNodeTypeSpecificParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
