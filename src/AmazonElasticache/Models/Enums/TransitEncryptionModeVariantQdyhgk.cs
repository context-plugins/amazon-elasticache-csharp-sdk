using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// A setting that allows you to migrate your clients to use in-transit encryption, with no downtime. You must set TransitEncryptionEnabled to true, for your existing cluster, and set TransitEncryptionMode to preferred in the same request to allow both encrypted and unencrypted connections at the same time. Once you migrate all your Valkey or Redis OSS clients to use encrypted connections you can set the value to required to allow encrypted connections only. Setting TransitEncryptionMode to required is a two-step process that requires you to first set the TransitEncryptionMode to preferred, after
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TransitEncryptionModeVariantQdyhgk>))]
public sealed class TransitEncryptionModeVariantQdyhgk : OpenStringEnum<TransitEncryptionModeVariantQdyhgk>
{
    private TransitEncryptionModeVariantQdyhgk(string value) : base(value)
    {
    }

    public static readonly TransitEncryptionModeVariantQdyhgk Preferred = new("preferred");

    public static readonly TransitEncryptionModeVariantQdyhgk Required = new("required");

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
