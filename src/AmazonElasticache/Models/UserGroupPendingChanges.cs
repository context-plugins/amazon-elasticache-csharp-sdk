using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record UserGroupPendingChanges
{
    /// <summary>
    /// The list of user IDs to remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIdsToRemove")]
    public IReadOnlyList<string>? UserIdsToRemove { get; init; }

    /// <summary>
    /// The list of user IDs to add.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIdsToAdd")]
    public IReadOnlyList<string>? UserIdsToAdd { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserGroupPendingChanges? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserIdsToRemove.ValueEquals(other.UserIdsToRemove)
            && UserIdsToAdd.ValueEquals(other.UserIdsToAdd)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserIdsToRemove);
        hash.AddValue(UserIdsToAdd);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
