using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The TLS mode to use when connecting to the source. Valid values are none and verify-ca.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceTlsMode>))]
public sealed class SourceTlsMode : OpenStringEnum<SourceTlsMode>
{
    private SourceTlsMode(string value) : base(value)
    {
    }

    public static readonly SourceTlsMode None = new("none");

    public static readonly SourceTlsMode VerifyCa = new("verify-ca");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onVerifyCa, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == VerifyCa => onVerifyCa(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onVerifyCa, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == VerifyCa) onVerifyCa();
        else otherwise(Value);
    }
}
