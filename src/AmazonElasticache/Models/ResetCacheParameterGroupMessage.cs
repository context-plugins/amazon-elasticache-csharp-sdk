using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ResetCacheParameterGroupMessage
{
    /// <summary>
    /// The name of the cache parameter group to reset.
    /// </summary>
    [JsonPropertyName("CacheParameterGroupName")]
    public required string CacheParameterGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// If true, all parameters in the cache parameter group are reset to their default values. If false, only the parameters listed by ParameterNameValues are reset to their default values. Valid values: true | false
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ResetAllParameters")]
    public bool? ResetAllParameters { get; init; }

    /// <summary>
    /// An array of parameter names to reset to their default values. If ResetAllParameters is true, do not use ParameterNameValues. If ResetAllParameters is false, you must specify the name of at least one parameter to reset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterNameValues")]
    public IReadOnlyList<ParameterNameValue>? ParameterNameValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ResetCacheParameterGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CacheParameterGroupName.ValueEquals(other.CacheParameterGroupName)
            && ResetAllParameters.ValueEquals(other.ResetAllParameters)
            && ParameterNameValues.ValueEquals(other.ParameterNameValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CacheParameterGroupName);
        hash.AddValue(ResetAllParameters);
        hash.AddValue(ParameterNameValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
