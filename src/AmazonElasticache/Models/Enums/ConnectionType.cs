using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The connection type for the serverless cache. Must be either vpc | public. If not specified, defaults to vpc.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionType>))]
public sealed class ConnectionType : OpenStringEnum<ConnectionType>
{
    private ConnectionType(string value) : base(value)
    {
    }

    public static readonly ConnectionType Vpc = new("vpc");

    public static readonly ConnectionType Public = new("public");

    public TResult Match<TResult>(Func<TResult> onVpc, Func<TResult> onPublic, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Vpc => onVpc(),
            _ when this == Public => onPublic(),
            _ => otherwise(Value)
        };

    public void Match(Action onVpc, Action onPublic, Action<string> otherwise)
    {
        if (this == Vpc) onVpc();
        else if (this == Public) onPublic();
        else otherwise(Value);
    }
}
