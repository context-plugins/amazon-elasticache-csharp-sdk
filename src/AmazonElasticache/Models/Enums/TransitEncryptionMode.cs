using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransitEncryptionMode>))]
public sealed class TransitEncryptionMode : OpenStringEnum<TransitEncryptionMode>
{
    private TransitEncryptionMode(string value) : base(value)
    {
    }

    public static readonly TransitEncryptionMode Preferred = new("preferred");

    public static readonly TransitEncryptionMode Required = new("required");

    public TResult Match<TResult>(Func<TResult> onPreferred,
        Func<TResult> onRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preferred => onPreferred(),
            _ when this == Required => onRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreferred, Action onRequired, Action<string> otherwise)
    {
        if (this == Preferred) onPreferred();
        else if (this == Required) onRequired();
        else otherwise(Value);
    }
}
