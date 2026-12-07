using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record User
{
    /// <summary>
    /// The ID of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserId")]
    public string? UserId { get; init; }

    /// <summary>
    /// The username of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserName")]
    public string? UserName { get; init; }

    /// <summary>
    /// Indicates the user status. Can be "active", "modifying" or "deleting".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The options are valkey or redis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The minimum engine version required, which is Redis OSS 6.0
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumEngineVersion")]
    public string? MinimumEngineVersion { get; init; }

    /// <summary>
    /// Access permissions string used for this user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessString")]
    public string? AccessString { get; init; }

    /// <summary>
    /// Returns a list of the user group IDs the user belongs to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserGroupIds")]
    public IReadOnlyList<string>? UserGroupIds { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Authentication")]
    public AuthenticationModel? Authentication { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ARN")]
    public string? Arn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(User? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserId.ValueEquals(other.UserId)
            && UserName.ValueEquals(other.UserName)
            && Status.ValueEquals(other.Status)
            && Engine.ValueEquals(other.Engine)
            && MinimumEngineVersion.ValueEquals(other.MinimumEngineVersion)
            && AccessString.ValueEquals(other.AccessString)
            && UserGroupIds.ValueEquals(other.UserGroupIds)
            && Authentication.ValueEquals(other.Authentication)
            && Arn.ValueEquals(other.Arn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserId);
        hash.AddValue(UserName);
        hash.AddValue(Status);
        hash.AddValue(Engine);
        hash.AddValue(MinimumEngineVersion);
        hash.AddValue(AccessString);
        hash.AddValue(UserGroupIds);
        hash.AddValue(Authentication);
        hash.AddValue(Arn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
