using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Refers to slow-log or engine-log.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogTypeLogDeliveryConfiguration>))]
public sealed class LogTypeLogDeliveryConfiguration : OpenStringEnum<LogTypeLogDeliveryConfiguration>
{
    private LogTypeLogDeliveryConfiguration(string value) : base(value)
    {
    }

    public static readonly LogTypeLogDeliveryConfiguration SlowLog = new("slow-log");

    public static readonly LogTypeLogDeliveryConfiguration EngineLog = new("engine-log");

    public TResult Match<TResult>(Func<TResult> onSlowLog,
        Func<TResult> onEngineLog,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SlowLog => onSlowLog(),
            _ when this == EngineLog => onEngineLog(),
            _ => otherwise(Value)
        };

    public void Match(Action onSlowLog, Action onEngineLog, Action<string> otherwise)
    {
        if (this == SlowLog) onSlowLog();
        else if (this == EngineLog) onEngineLog();
        else otherwise(Value);
    }
}
