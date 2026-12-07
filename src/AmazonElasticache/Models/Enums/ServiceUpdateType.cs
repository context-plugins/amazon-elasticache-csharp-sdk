using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Reflects the nature of the service update
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ServiceUpdateType>))]
public sealed class ServiceUpdateType : OpenStringEnum<ServiceUpdateType>
{
    private ServiceUpdateType(string value) : base(value)
    {
    }

    public static readonly ServiceUpdateType SecurityUpdate = new("security-update");

    public TResult Match<TResult>(Func<TResult> onSecurityUpdate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SecurityUpdate => onSecurityUpdate(),
            _ => otherwise(Value)
        };

    public void Match(Action onSecurityUpdate, Action<string> otherwise)
    {
        if (this == SecurityUpdate) onSecurityUpdate();
        else otherwise(Value);
    }
}
