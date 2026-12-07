using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record CacheParameterGroupStatus
{
    /// <summary>
    /// The name of the cache parameter group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheParameterGroupName")]
    public string? CacheParameterGroupName { get; init; }

    /// <summary>
    /// The status of parameter updates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterApplyStatus")]
    public string? ParameterApplyStatus { get; init; }

    /// <summary>
    /// A list of the cache node IDs which need to be rebooted for parameter changes to be applied. A node ID is a numeric identifier (0001, 0002, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeIdsToReboot")]
    public IReadOnlyList<string>? CacheNodeIdsToReboot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacheParameterGroupStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CacheParameterGroupName.ValueEquals(other.CacheParameterGroupName)
            && ParameterApplyStatus.ValueEquals(other.ParameterApplyStatus)
            && CacheNodeIdsToReboot.ValueEquals(other.CacheNodeIdsToReboot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CacheParameterGroupName);
        hash.AddValue(ParameterApplyStatus);
        hash.AddValue(CacheNodeIdsToReboot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
