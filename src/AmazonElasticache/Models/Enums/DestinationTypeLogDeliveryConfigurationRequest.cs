using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specify either cloudwatch-logs or kinesis-firehose as the destination type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationTypeLogDeliveryConfigurationRequest>))]
public sealed class DestinationTypeLogDeliveryConfigurationRequest : OpenStringEnum<DestinationTypeLogDeliveryConfigurationRequest>
{
    private DestinationTypeLogDeliveryConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly DestinationTypeLogDeliveryConfigurationRequest CloudwatchLogs = new("cloudwatch-logs");

    public static readonly DestinationTypeLogDeliveryConfigurationRequest KinesisFirehose = new("kinesis-firehose");

    public TResult Match<TResult>(Func<TResult> onCloudwatchLogs,
        Func<TResult> onKinesisFirehose,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CloudwatchLogs => onCloudwatchLogs(),
            _ when this == KinesisFirehose => onKinesisFirehose(),
            _ => otherwise(Value)
        };

    public void Match(Action onCloudwatchLogs, Action onKinesisFirehose, Action<string> otherwise)
    {
        if (this == CloudwatchLogs) onCloudwatchLogs();
        else if (this == KinesisFirehose) onKinesisFirehose();
        else otherwise(Value);
    }
}
