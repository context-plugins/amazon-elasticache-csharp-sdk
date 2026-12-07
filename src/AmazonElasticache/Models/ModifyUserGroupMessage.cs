using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ModifyUserGroupMessage
{
    /// <summary>
    /// The ID of the user group.
    /// </summary>
    [JsonPropertyName("UserGroupId")]
    public required string UserGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of user IDs to add to the user group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIdsToAdd")]
    public IReadOnlyList<string>? UserIdsToAdd { get; init; }

    /// <summary>
    /// The list of user IDs to remove from the user group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIdsToRemove")]
    public IReadOnlyList<string>? UserIdsToRemove { get; init; }

    /// <summary>
    /// Modifies the engine listed in a user group. The options are valkey or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ModifyUserGroupMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserGroupId.ValueEquals(other.UserGroupId)
            && UserIdsToAdd.ValueEquals(other.UserIdsToAdd)
            && UserIdsToRemove.ValueEquals(other.UserIdsToRemove)
            && Engine.ValueEquals(other.Engine)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserGroupId);
        hash.AddValue(UserIdsToAdd);
        hash.AddValue(UserIdsToRemove);
        hash.AddValue(Engine);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
