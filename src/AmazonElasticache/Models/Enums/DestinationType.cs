using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Returns the destination type, either CloudWatch Logs or Kinesis Data Firehose.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationType>))]
public sealed class DestinationType : OpenStringEnum<DestinationType>
{
    private DestinationType(string value) : base(value)
    {
    }

    public static readonly DestinationType CloudwatchLogs = new("cloudwatch-logs");

    public static readonly DestinationType KinesisFirehose = new("kinesis-firehose");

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
