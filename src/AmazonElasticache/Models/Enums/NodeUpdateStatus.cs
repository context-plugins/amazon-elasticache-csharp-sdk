using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The update status of the node
/// </summary>
[JsonConverter(typeof(StringEnumConverter<NodeUpdateStatus>))]
public sealed class NodeUpdateStatus : OpenStringEnum<NodeUpdateStatus>
{
    private NodeUpdateStatus(string value) : base(value)
    {
    }

    public static readonly NodeUpdateStatus NotApplied = new("not-applied");

    public static readonly NodeUpdateStatus WaitingToStart = new("waiting-to-start");

    public static readonly NodeUpdateStatus InProgress = new("in-progress");

    public static readonly NodeUpdateStatus Stopping = new("stopping");

    public static readonly NodeUpdateStatus Stopped = new("stopped");

    public static readonly NodeUpdateStatus Complete = new("complete");

    public TResult Match<TResult>(Func<TResult> onNotApplied,
        Func<TResult> onWaitingToStart,
        Func<TResult> onInProgress,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotApplied => onNotApplied(),
            _ when this == WaitingToStart => onWaitingToStart(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotApplied,
        Action onWaitingToStart,
        Action onInProgress,
        Action onStopping,
        Action onStopped,
        Action onComplete,
        Action<string> otherwise)
    {
        if (this == NotApplied) onNotApplied();
        else if (this == WaitingToStart) onWaitingToStart();
        else if (this == InProgress) onInProgress();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
