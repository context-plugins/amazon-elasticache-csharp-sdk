using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Returns the log format, either JSON or TEXT
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LogFormat>))]
public sealed class LogFormat : OpenStringEnum<LogFormat>
{
    private LogFormat(string value) : base(value)
    {
    }

    public static readonly LogFormat Text = new("text");

    public static readonly LogFormat Json = new("json");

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
