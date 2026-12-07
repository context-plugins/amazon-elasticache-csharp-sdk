using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ModifyCacheParameterGroupMessage
{
    /// <summary>
    /// The name of the cache parameter group to modify.
    /// </summary>
    [JsonPropertyName("CacheParameterGroupName")]
    public required string CacheParameterGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An array of parameter names and values for the parameter update. You must supply at least one parameter name and value; subsequent arguments are optional. A maximum of 20 parameters may be modified per request.
    /// </summary>
    [JsonPropertyName("ParameterNameValues")]
    public required IReadOnlyList<ParameterNameValue> ParameterNameValues
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyCacheParameterGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CacheParameterGroupName.ValueEquals(other.CacheParameterGroupName)
            && ParameterNameValues.ValueEquals(other.ParameterNameValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CacheParameterGroupName);
        hash.AddValue(ParameterNameValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
