using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionCreateUserGroupRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateUserGroup";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The ID of the user group. This value is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("UserGroupId")]
    public required string UserGroupId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Sets the engine listed in a user group. The options are valkey or redis.
    /// </summary>
    [JsonPropertyName("Engine")]
    public required string Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of user IDs that belong to the user group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserIds")]
    public IReadOnlyList<string>? UserIds { get; init; }

    /// <summary>
    /// A list of tags to be added to this resource. A tag is a key-value pair. A tag key must be accompanied by a tag value, although null is accepted. Available for Valkey and Redis OSS only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateUserGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && UserGroupId.ValueEquals(other.UserGroupId)
            && Engine.ValueEquals(other.Engine)
            && UserIds.ValueEquals(other.UserIds)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(UserGroupId);
        hash.AddValue(Engine);
        hash.AddValue(UserIds);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
