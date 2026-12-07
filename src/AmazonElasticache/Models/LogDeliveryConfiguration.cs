using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record LogDeliveryConfiguration
{
    /// <summary>
    /// Refers to slow-log or engine-log.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogType")]
    public LogTypeLogDeliveryConfiguration? LogType { get; init; }

    /// <summary>
    /// Returns the destination type, either cloudwatch-logs or kinesis-firehose.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationType")]
    public DestinationTypeLogDeliveryConfiguration? DestinationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDetails")]
    public DestinationDetails? DestinationDetails { get; init; }

    /// <summary>
    /// Returns the log format, either JSON or TEXT.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFormat")]
    public LogFormatLogDeliveryConfiguration? LogFormat { get; init; }

    /// <summary>
    /// Returns the log delivery configuration status. Values are one of enabling | disabling | modifying | active | error
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// Returns an error message for the log delivery configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
