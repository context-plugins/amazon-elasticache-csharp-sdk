using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionStartMigrationRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "StartMigration";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The name of the serverless cache to which data is being migrated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessCacheName")]
    public string? ServerlessCacheName { get; init; }

    /// <summary>
    /// The ID of the replication group to which data should be migrated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupId")]
    public string? ReplicationGroupId { get; init; }

    /// <summary>
    /// The list of endpoints from which to migrate data. For Valkey or Redis OSS (cluster mode disabled), the list should have only one element. For serverless cache migrations, ElastiCache uses the endpoint that you provided in PrepareMigration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerNodeEndpointList")]
    public IReadOnlyList<CustomerNodeEndpoint>? CustomerNodeEndpointList { get; init; }

    /// <summary>
    /// Specifies whether ElastiCache automatically attempts to complete the migration after data sync is established.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoCutover")]
    public bool? AutoCutover { get; init; }

    /// <summary>
    /// Specifies whether ElastiCache deletes existing data in the serverless cache before migration begins. After StopMigration, StartMigration requires this option to restart the data sync.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClearTargetCacheData")]
    public bool? ClearTargetCacheData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionStartMigrationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ServerlessCacheName.ValueEquals(other.ServerlessCacheName)
            && ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && CustomerNodeEndpointList.ValueEquals(other.CustomerNodeEndpointList)
            && AutoCutover.ValueEquals(other.AutoCutover)
            && ClearTargetCacheData.ValueEquals(other.ClearTargetCacheData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ServerlessCacheName);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(CustomerNodeEndpointList);
        hash.AddValue(AutoCutover);
        hash.AddValue(ClearTargetCacheData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
