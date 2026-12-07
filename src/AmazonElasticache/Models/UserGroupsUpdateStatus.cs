using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record UserGroupsUpdateStatus
{
    /// <summary>
    /// The ID of the user group to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIdsToAdd")]
    public IReadOnlyList<string>? UserGroupIdsToAdd { get; init; }

    /// <summary>
    /// The ID of the user group to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIdsToRemove")]
    public IReadOnlyList<string>? UserGroupIdsToRemove { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserGroupsUpdateStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserGroupIdsToAdd.ValueEquals(other.UserGroupIdsToAdd)
            && UserGroupIdsToRemove.ValueEquals(other.UserGroupIdsToRemove)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserGroupIdsToAdd);
        hash.AddValue(UserGroupIdsToRemove);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
