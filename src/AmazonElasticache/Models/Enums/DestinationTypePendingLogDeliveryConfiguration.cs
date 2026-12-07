using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Returns the destination type, either CloudWatch Logs or Kinesis Data Firehose.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationTypePendingLogDeliveryConfiguration>))]
public sealed class DestinationTypePendingLogDeliveryConfiguration : OpenStringEnum<DestinationTypePendingLogDeliveryConfiguration>
{
    private DestinationTypePendingLogDeliveryConfiguration(string value) : base(value)
    {
    }

    public static readonly DestinationTypePendingLogDeliveryConfiguration CloudwatchLogs = new("cloudwatch-logs");

    public static readonly DestinationTypePendingLogDeliveryConfiguration KinesisFirehose = new("kinesis-firehose");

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
