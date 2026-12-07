using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ServiceUpdate
{
    /// <summary>
    /// The unique ID of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateName")]
    public string? ServiceUpdateName { get; init; }

    /// <summary>
    /// The date when the service update is initially available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateReleaseDate")]
    public DateTimeOffset? ServiceUpdateReleaseDate { get; init; }

    /// <summary>
    /// The date after which the service update is no longer available
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateEndDate")]
    public DateTimeOffset? ServiceUpdateEndDate { get; init; }

    /// <summary>
    /// The severity of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateSeverity")]
    public ServiceUpdateSeverity? ServiceUpdateSeverity { get; init; }

    /// <summary>
    /// The recommendend date to apply the service update in order to ensure compliance. For information on compliance, see Self-Service Security Updates for Compliance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateRecommendedApplyByDate")]
    public DateTimeOffset? ServiceUpdateRecommendedApplyByDate { get; init; }

    /// <summary>
    /// The status of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateStatus")]
    public ServiceUpdateStatusServiceUpdate? ServiceUpdateStatus { get; init; }

    /// <summary>
    /// Provides details of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateDescription")]
    public string? ServiceUpdateDescription { get; init; }

    /// <summary>
    /// Reflects the nature of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateType")]
    public ServiceUpdateType? ServiceUpdateType { get; init; }

    /// <summary>
    /// The Elasticache engine to which the update applies. Either Valkey, Redis OSS or Memcached.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Engine")]
    public string? Engine { get; init; }

    /// <summary>
    /// The Elasticache engine version to which the update applies. Either Valkey, Redis OSS or Memcached engine version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EngineVersion")]
    public string? EngineVersion { get; init; }

    /// <summary>
    /// Indicates whether the service update will be automatically applied once the recommended apply-by date has expired.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AutoUpdateAfterRecommendedApplyByDate")]
    public bool? AutoUpdateAfterRecommendedApplyByDate { get; init; }

    /// <summary>
    /// The estimated length of time the service update will take
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EstimatedUpdateTime")]
    public string? EstimatedUpdateTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
