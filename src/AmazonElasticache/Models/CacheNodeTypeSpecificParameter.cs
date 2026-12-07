using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record CacheNodeTypeSpecificParameter
{
    /// <summary>
    /// The name of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterName")]
    public string? ParameterName { get; init; }

    /// <summary>
    /// A description of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The source of the parameter value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The valid data type for the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataType")]
    public string? DataType { get; init; }

    /// <summary>
    /// The valid range of values for the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedValues")]
    public string? AllowedValues { get; init; }

    /// <summary>
    /// Indicates whether (true) or not (false) the parameter can be modified. Some parameters have security or operational implications that prevent them from being changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsModifiable")]
    public bool? IsModifiable { get; init; }

    /// <summary>
    /// The earliest cache engine version to which the parameter can apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumEngineVersion")]
    public string? MinimumEngineVersion { get; init; }

    /// <summary>
    /// A list of cache node types and their corresponding values for this parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeTypeSpecificValues")]
    public IReadOnlyList<CacheNodeTypeSpecificValue>? CacheNodeTypeSpecificValues { get; init; }

    /// <summary>
    /// Indicates whether a change to the parameter is applied immediately or requires a reboot for the change to be applied. You can force a reboot or wait until the next maintenance window's reboot. For more information, see Rebooting a Cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeType")]
    public ChangeType? ChangeType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CacheNodeTypeSpecificParameter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ParameterName.ValueEquals(other.ParameterName)
            && Description.ValueEquals(other.Description)
            && Source.ValueEquals(other.Source)
            && DataType.ValueEquals(other.DataType)
            && AllowedValues.ValueEquals(other.AllowedValues)
            && IsModifiable.ValueEquals(other.IsModifiable)
            && MinimumEngineVersion.ValueEquals(other.MinimumEngineVersion)
            && CacheNodeTypeSpecificValues.ValueEquals(other.CacheNodeTypeSpecificValues)
            && ChangeType.ValueEquals(other.ChangeType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ParameterName);
        hash.AddValue(Description);
        hash.AddValue(Source);
        hash.AddValue(DataType);
        hash.AddValue(AllowedValues);
        hash.AddValue(IsModifiable);
        hash.AddValue(MinimumEngineVersion);
        hash.AddValue(CacheNodeTypeSpecificValues);
        hash.AddValue(ChangeType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
