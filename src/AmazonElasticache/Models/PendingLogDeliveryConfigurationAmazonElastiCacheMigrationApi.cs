using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record PendingLogDeliveryConfigurationAmazonElastiCacheMigrationApi
{
    /// <summary>
    /// Refers to slow-log or engine-log..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogType")]
    public LogTypePendingLogDeliveryConfiguration? LogType { get; init; }

    /// <summary>
    /// Returns the destination type, either CloudWatch Logs or Kinesis Data Firehose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationType")]
    public DestinationTypePendingLogDeliveryConfiguration? DestinationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDetails")]
    public DestinationDetails? DestinationDetails { get; init; }

    /// <summary>
    /// Returns the log format, either JSON or TEXT
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFormat")]
    public LogFormatPendingLogDeliveryConfiguration? LogFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
