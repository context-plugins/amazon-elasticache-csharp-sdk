using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record EngineDefaults
{
    /// <summary>
    /// Specifies the name of the cache parameter group family to which the engine default parameters apply. Valid values are: memcached1.4 | memcached1.5 | memcached1.6 | redis2.6 | redis2.8 | redis3.2 | redis4.0 | redis5.0 | redis6.0 | redis6.x | redis7
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroupFamily")]
    public string? CacheParameterGroupFamily { get; init; }

    /// <summary>
    /// Provides an identifier to allow retrieval of paginated results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    /// <summary>
    /// Contains a list of engine default parameters.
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

    public virtual bool Equals(EngineDefaults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CacheParameterGroupFamily.ValueEquals(other.CacheParameterGroupFamily)
            && Marker.ValueEquals(other.Marker)
            && Parameters.ValueEquals(other.Parameters)
            && CacheNodeTypeSpecificParameters.ValueEquals(other.CacheNodeTypeSpecificParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CacheParameterGroupFamily);
        hash.AddValue(Marker);
        hash.AddValue(Parameters);
        hash.AddValue(CacheNodeTypeSpecificParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
