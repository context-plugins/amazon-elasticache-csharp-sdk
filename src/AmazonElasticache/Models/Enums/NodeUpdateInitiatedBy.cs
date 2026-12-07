using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Reflects whether the update was initiated by the customer or automatically applied
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeUpdateInitiatedBy>))]
public sealed class NodeUpdateInitiatedBy : OpenStringEnum<NodeUpdateInitiatedBy>
{
    private NodeUpdateInitiatedBy(string value) : base(value)
    {
    }

    public static readonly NodeUpdateInitiatedBy System = new("system");

    public static readonly NodeUpdateInitiatedBy Customer = new("customer");

    public TResult Match<TResult>(Func<TResult> onSystem, Func<TResult> onCustomer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == System => onSystem(),
            _ when this == Customer => onCustomer(),
            _ => otherwise(Value)
        };

    public void Match(Action onSystem, Action onCustomer, Action<string> otherwise)
    {
        if (this == System) onSystem();
        else if (this == Customer) onCustomer();
        else otherwise(Value);
    }
}
