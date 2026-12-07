using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies either JSON or TEXT
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogFormatLogDeliveryConfigurationRequest>))]
public sealed class LogFormatLogDeliveryConfigurationRequest : OpenStringEnum<LogFormatLogDeliveryConfigurationRequest>
{
    private LogFormatLogDeliveryConfigurationRequest(string value) : base(value)
    {
    }

    public static readonly LogFormatLogDeliveryConfigurationRequest Text = new("text");

    public static readonly LogFormatLogDeliveryConfigurationRequest Json = new("json");

    public TResult Match<TResult>(Func<TResult> onText, Func<TResult> onJson, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Json => onJson(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onJson, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Json) onJson();
        else otherwise(Value);
    }
}
