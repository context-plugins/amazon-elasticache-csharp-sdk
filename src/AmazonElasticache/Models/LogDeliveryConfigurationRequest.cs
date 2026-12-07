using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record LogDeliveryConfigurationRequest
{
    /// <summary>
    /// Refers to slow-log or engine-log..
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogType")]
    public LogType? LogType { get; init; }

    /// <summary>
    /// Specify either cloudwatch-logs or kinesis-firehose as the destination type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationType")]
    public DestinationTypeLogDeliveryConfigurationRequest? DestinationType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationDetails")]
    public DestinationDetails? DestinationDetails { get; init; }

    /// <summary>
    /// Specifies either JSON or TEXT
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogFormat")]
    public LogFormatLogDeliveryConfigurationRequest? LogFormat { get; init; }

    /// <summary>
    /// Specify if log delivery is enabled. Default true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Enabled")]
    public bool? Enabled { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
