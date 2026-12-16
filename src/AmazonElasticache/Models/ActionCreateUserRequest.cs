using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionCreateUserRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "CreateUser";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The ID of the user. This value is stored as a lowercase string.
    /// </summary>
    [JsonPropertyName("UserId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The username of the user.
    /// </summary>
    [JsonPropertyName("UserName")]
    public required string UserName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The options are valkey or redis.
    /// </summary>
    [JsonPropertyName("Engine")]
    public required string Engine
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Passwords used for this user. You can create up to two passwords for each user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Passwords")]
    public IReadOnlyList<string>? Passwords { get; init; }

    /// <summary>
    /// Access permissions string used for this user.
    /// </summary>
    [JsonPropertyName("AccessString")]
    public required string AccessString
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates a password is not required for this user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoPasswordRequired")]
    public bool? NoPasswordRequired { get; init; }

    /// <summary>
    /// A list of tags to be added to this resource. A tag is a key-value pair. A tag key must be accompanied by a tag value, although null is accepted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationMode")]
    public AuthenticationMode? AuthenticationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionCreateUserRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && UserId.ValueEquals(other.UserId)
            && UserName.ValueEquals(other.UserName)
            && Engine.ValueEquals(other.Engine)
            && Passwords.ValueEquals(other.Passwords)
            && AccessString.ValueEquals(other.AccessString)
            && NoPasswordRequired.ValueEquals(other.NoPasswordRequired)
            && Tags.ValueEquals(other.Tags)
            && AuthenticationMode.ValueEquals(other.AuthenticationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(UserId);
        hash.AddValue(UserName);
        hash.AddValue(Engine);
        hash.AddValue(Passwords);
        hash.AddValue(AccessString);
        hash.AddValue(NoPasswordRequired);
        hash.AddValue(Tags);
        hash.AddValue(AuthenticationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
