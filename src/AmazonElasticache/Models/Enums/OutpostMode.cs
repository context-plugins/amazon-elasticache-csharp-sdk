using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies whether the nodes in the cluster are created in a single outpost or across multiple outposts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OutpostMode>))]
public sealed class OutpostMode : OpenStringEnum<OutpostMode>
{
    private OutpostMode(string value) : base(value)
    {
    }

    public static readonly OutpostMode SingleOutpost = new("single-outpost");

    public static readonly OutpostMode CrossOutpost = new("cross-outpost");

    public TResult Match<TResult>(Func<TResult> onSingleOutpost,
        Func<TResult> onCrossOutpost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleOutpost => onSingleOutpost(),
            _ when this == CrossOutpost => onCrossOutpost(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleOutpost, Action onCrossOutpost, Action<string> otherwise)
    {
        if (this == SingleOutpost) onSingleOutpost();
        else if (this == CrossOutpost) onCrossOutpost();
        else otherwise(Value);
    }
}
