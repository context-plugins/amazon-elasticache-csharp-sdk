using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Indicates the type of encryption for data stored at rest in the serverless cache. Serverless caches are always encrypted at rest. The value is sse-elasticache if an ElastiCache service-managed key is used, or sse-kms if a customer-managed KMS key is used.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StorageEncryptionTypeServerlessCache>))]
public sealed class StorageEncryptionTypeServerlessCache : OpenStringEnum<StorageEncryptionTypeServerlessCache>
{
    private StorageEncryptionTypeServerlessCache(string value) : base(value)
    {
    }

    public static readonly StorageEncryptionTypeServerlessCache None = new("none");

    public static readonly StorageEncryptionTypeServerlessCache SseElasticache = new("sse-elasticache");

    public static readonly StorageEncryptionTypeServerlessCache SseKms = new("sse-kms");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onSseElasticache,
        Func<TResult> onSseKms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == SseElasticache => onSseElasticache(),
            _ when this == SseKms => onSseKms(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onSseElasticache, Action onSseKms, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == SseElasticache) onSseElasticache();
        else if (this == SseKms) onSseKms();
        else otherwise(Value);
    }
}
