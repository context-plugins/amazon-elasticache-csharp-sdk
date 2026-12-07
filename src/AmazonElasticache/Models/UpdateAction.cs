using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record UpdateAction
{
    /// <summary>
    /// The ID of the replication group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReplicationGroupId")]
    public string? ReplicationGroupId { get; init; }

    /// <summary>
    /// The ID of the cache cluster
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheClusterId")]
    public string? CacheClusterId { get; init; }

    /// <summary>
    /// The unique ID of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateName")]
    public string? ServiceUpdateName { get; init; }

    /// <summary>
    /// The date the update is first available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateReleaseDate")]
    public DateTimeOffset? ServiceUpdateReleaseDate { get; init; }

    /// <summary>
    /// The severity of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateSeverity")]
    public ServiceUpdateSeverity? ServiceUpdateSeverity { get; init; }

    /// <summary>
    /// The status of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateStatus")]
    public ServiceUpdateStatusUpdateAction? ServiceUpdateStatus { get; init; }

    /// <summary>
    /// The recommended date to apply the service update to ensure compliance. For information on compliance, see Self-Service Security Updates for Compliance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateRecommendedApplyByDate")]
    public DateTimeOffset? ServiceUpdateRecommendedApplyByDate { get; init; }

    /// <summary>
    /// Reflects the nature of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateType")]
    public ServiceUpdateType? ServiceUpdateType { get; init; }

    /// <summary>
    /// The date that the service update is available to a replication group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateActionAvailableDate")]
    public DateTimeOffset? UpdateActionAvailableDate { get; init; }

    /// <summary>
    /// The status of the update action
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateActionStatus")]
    public UpdateActionStatusUpdateAction? UpdateActionStatus { get; init; }

    /// <summary>
    /// The progress of the service update on the replication group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodesUpdated")]
    public string? NodesUpdated { get; init; }

    /// <summary>
    /// The date when the UpdateActionStatus was last modified
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateActionStatusModifiedDate")]
    public DateTimeOffset? UpdateActionStatusModifiedDate { get; init; }

    /// <summary>
    /// If yes, all nodes in the replication group have been updated by the recommended apply-by date. If no, at least one node in the replication group have not been updated by the recommended apply-by date. If N/A, the replication group was created after the recommended apply-by date.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SlaMet")]
    public SlaMet? SlaMet { get; init; }

    /// <summary>
    /// The status of the service update on the node group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupUpdateStatus")]
    public IReadOnlyList<NodeGroupUpdateStatus>? NodeGroupUpdateStatus { get; init; }

    /// <summary>
    /// The status of the service update on the cache node
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CacheNodeUpdateStatus")]
    public IReadOnlyList<CacheNodeUpdateStatus>? CacheNodeUpdateStatus { get; init; }

    /// <summary>
    /// The estimated length of time for the update to complete
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedUpdateTime")]
    public string? EstimatedUpdateTime { get; init; }

    /// <summary>
    /// The Elasticache engine to which the update applies. Either Valkey, Redis OSS or Memcached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ReplicationGroupId.ValueEquals(other.ReplicationGroupId)
            && CacheClusterId.ValueEquals(other.CacheClusterId)
            && ServiceUpdateName.ValueEquals(other.ServiceUpdateName)
            && ServiceUpdateReleaseDate.ValueEquals(other.ServiceUpdateReleaseDate)
            && ServiceUpdateSeverity.ValueEquals(other.ServiceUpdateSeverity)
            && ServiceUpdateStatus.ValueEquals(other.ServiceUpdateStatus)
            && ServiceUpdateRecommendedApplyByDate.ValueEquals(other.ServiceUpdateRecommendedApplyByDate)
            && ServiceUpdateType.ValueEquals(other.ServiceUpdateType)
            && UpdateActionAvailableDate.ValueEquals(other.UpdateActionAvailableDate)
            && UpdateActionStatus.ValueEquals(other.UpdateActionStatus)
            && NodesUpdated.ValueEquals(other.NodesUpdated)
            && UpdateActionStatusModifiedDate.ValueEquals(other.UpdateActionStatusModifiedDate)
            && SlaMet.ValueEquals(other.SlaMet)
            && NodeGroupUpdateStatus.ValueEquals(other.NodeGroupUpdateStatus)
            && CacheNodeUpdateStatus.ValueEquals(other.CacheNodeUpdateStatus)
            && EstimatedUpdateTime.ValueEquals(other.EstimatedUpdateTime)
            && Engine.ValueEquals(other.Engine)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ReplicationGroupId);
        hash.AddValue(CacheClusterId);
        hash.AddValue(ServiceUpdateName);
        hash.AddValue(ServiceUpdateReleaseDate);
        hash.AddValue(ServiceUpdateSeverity);
        hash.AddValue(ServiceUpdateStatus);
        hash.AddValue(ServiceUpdateRecommendedApplyByDate);
        hash.AddValue(ServiceUpdateType);
        hash.AddValue(UpdateActionAvailableDate);
        hash.AddValue(UpdateActionStatus);
        hash.AddValue(NodesUpdated);
        hash.AddValue(UpdateActionStatusModifiedDate);
        hash.AddValue(SlaMet);
        hash.AddValue(NodeGroupUpdateStatus);
        hash.AddValue(CacheNodeUpdateStatus);
        hash.AddValue(EstimatedUpdateTime);
        hash.AddValue(Engine);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
