using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record PendingModifiedValues
{
    /// <summary>
    /// The new number of cache nodes for the cluster. For clusters running Valkey or Redis OSS, this value must be 1. For clusters running Memcached, this value must be between 1 and 40.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NumCacheNodes")]
    public int? NumCacheNodes { get; init; }

    /// <summary>
    /// A list of cache node IDs that are being removed (or will be removed) from the cluster. A node ID is a 4-digit numeric identifier (0001, 0002, etc.).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeIdsToRemove")]
    public IReadOnlyList<string>? CacheNodeIdsToRemove { get; init; }

    /// <summary>
    /// The new cache engine version that the cluster runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// The cache node type that this cluster or replication group is scaled to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeType")]
    public string? CacheNodeType { get; init; }

    /// <summary>
    /// The auth token status
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthTokenStatus")]
    public AuthTokenStatus? AuthTokenStatus { get; init; }

    /// <summary>
    /// The log delivery configurations being modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogDeliveryConfigurations")]
    public IReadOnlyList<PendingLogDeliveryConfiguration>? LogDeliveryConfigurations { get; init; }

    /// <summary>
    /// A flag that enables in-transit encryption when set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionEnabled")]
    public bool? TransitEncryptionEnabled { get; init; }

    /// <summary>
    /// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TransitEncryptionMode")]
    public TransitEncryptionMode? TransitEncryptionMode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScaleConfig")]
    public ScaleConfig? ScaleConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PendingModifiedValues? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NumCacheNodes.ValueEquals(other.NumCacheNodes)
            && CacheNodeIdsToRemove.ValueEquals(other.CacheNodeIdsToRemove)
            && EngineVersion.ValueEquals(other.EngineVersion)
            && CacheNodeType.ValueEquals(other.CacheNodeType)
            && AuthTokenStatus.ValueEquals(other.AuthTokenStatus)
            && LogDeliveryConfigurations.ValueEquals(other.LogDeliveryConfigurations)
            && TransitEncryptionEnabled.ValueEquals(other.TransitEncryptionEnabled)
            && TransitEncryptionMode.ValueEquals(other.TransitEncryptionMode)
            && ScaleConfig.ValueEquals(other.ScaleConfig)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NumCacheNodes);
        hash.AddValue(CacheNodeIdsToRemove);
        hash.AddValue(EngineVersion);
        hash.AddValue(CacheNodeType);
        hash.AddValue(AuthTokenStatus);
        hash.AddValue(LogDeliveryConfigurations);
        hash.AddValue(TransitEncryptionEnabled);
        hash.AddValue(TransitEncryptionMode);
        hash.AddValue(ScaleConfig);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
