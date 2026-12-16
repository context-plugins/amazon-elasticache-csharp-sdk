using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionModifyCacheSubnetGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyCacheSubnetGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The name for the cache subnet group. This value is stored as a lowercase string. Constraints: Must contain no more than 255 alphanumeric characters or hyphens. Example: mysubnetgroup
    /// </summary>
    [JsonPropertyName("CacheSubnetGroupName")]
    public required string CacheSubnetGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheSubnetGroupDescription")]
    public string? CacheSubnetGroupDescription { get; init; }

    /// <summary>
    /// The EC2 subnet IDs for the cache subnet group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetIds")]
    public IReadOnlyList<string>? SubnetIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyCacheSubnetGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && CacheSubnetGroupName.ValueEquals(other.CacheSubnetGroupName)
            && CacheSubnetGroupDescription.ValueEquals(other.CacheSubnetGroupDescription)
            && SubnetIds.ValueEquals(other.SubnetIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(CacheSubnetGroupName);
        hash.AddValue(CacheSubnetGroupDescription);
        hash.AddValue(SubnetIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
