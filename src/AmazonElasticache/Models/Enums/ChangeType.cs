using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Indicates whether a change to the parameter is applied immediately or requires a reboot for the change to be applied. You can force a reboot or wait until the next maintenance window's reboot. For more information, see Rebooting a Cluster.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ChangeType>))]
public sealed class ChangeType : OpenStringEnum<ChangeType>
{
    private ChangeType(string value) : base(value)
    {
    }

    public static readonly ChangeType Immediate = new("immediate");

    public static readonly ChangeType RequiresReboot = new("requires-reboot");

    public TResult Match<TResult>(Func<TResult> onImmediate,
        Func<TResult> onRequiresReboot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Immediate => onImmediate(),
            _ when this == RequiresReboot => onRequiresReboot(),
            _ => otherwise(Value)
        };

    public void Match(Action onImmediate, Action onRequiresReboot, Action<string> otherwise)
    {
        if (this == Immediate) onImmediate();
        else if (this == RequiresReboot) onRequiresReboot();
        else otherwise(Value);
    }
}
