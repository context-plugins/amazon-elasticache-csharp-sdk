using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// If yes, all nodes in the replication group have been updated by the recommended apply-by date. If no, at least one node in the replication group have not been updated by the recommended apply-by date. If N/A, the replication group was created after the recommended apply-by date.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SlaMet>))]
public sealed class SlaMet : OpenStringEnum<SlaMet>
{
    private SlaMet(string value) : base(value)
    {
    }

    public static readonly SlaMet Yes = new("yes");

    public static readonly SlaMet No = new("no");

    public static readonly SlaMet Na = new("n/a");

    public TResult Match<TResult>(Func<TResult> onYes,
        Func<TResult> onNo,
        Func<TResult> onNa,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Yes => onYes(),
            _ when this == No => onNo(),
            _ when this == Na => onNa(),
            _ => otherwise(Value)
        };

    public void Match(Action onYes, Action onNo, Action onNa, Action<string> otherwise)
    {
        if (this == Yes) onYes();
        else if (this == No) onNo();
        else if (this == Na) onNa();
        else otherwise(Value);
    }
}
