using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionModifyUserRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "ModifyUser";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The ID of the user.
    /// </summary>
    [JsonPropertyName("UserId")]
    public required string UserId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Access permissions string used for this user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessString")]
    public string? AccessString { get; init; }

    /// <summary>
    /// Adds additional user permissions to the access string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AppendAccessString")]
    public string? AppendAccessString { get; init; }

    /// <summary>
    /// The passwords belonging to the user. You are allowed up to two.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Passwords")]
    public IReadOnlyList<string>? Passwords { get; init; }

    /// <summary>
    /// Indicates no password is required for the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NoPasswordRequired")]
    public bool? NoPasswordRequired { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthenticationMode")]
    public AuthenticationMode? AuthenticationMode { get; init; }

    /// <summary>
    /// Modifies the engine listed for a user. The options are valkey or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionModifyUserRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && UserId.ValueEquals(other.UserId)
            && AccessString.ValueEquals(other.AccessString)
            && AppendAccessString.ValueEquals(other.AppendAccessString)
            && Passwords.ValueEquals(other.Passwords)
            && NoPasswordRequired.ValueEquals(other.NoPasswordRequired)
            && AuthenticationMode.ValueEquals(other.AuthenticationMode)
            && Engine.ValueEquals(other.Engine)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(UserId);
        hash.AddValue(AccessString);
        hash.AddValue(AppendAccessString);
        hash.AddValue(Passwords);
        hash.AddValue(NoPasswordRequired);
        hash.AddValue(AuthenticationMode);
        hash.AddValue(Engine);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
