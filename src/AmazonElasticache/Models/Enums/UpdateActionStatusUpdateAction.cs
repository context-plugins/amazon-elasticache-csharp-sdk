using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The status of the update action
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateActionStatusUpdateAction>))]
public sealed class UpdateActionStatusUpdateAction : OpenStringEnum<UpdateActionStatusUpdateAction>
{
    private UpdateActionStatusUpdateAction(string value) : base(value)
    {
    }

    public static readonly UpdateActionStatusUpdateAction NotApplied = new("not-applied");

    public static readonly UpdateActionStatusUpdateAction WaitingToStart = new("waiting-to-start");

    public static readonly UpdateActionStatusUpdateAction InProgress = new("in-progress");

    public static readonly UpdateActionStatusUpdateAction Stopping = new("stopping");

    public static readonly UpdateActionStatusUpdateAction Stopped = new("stopped");

    public static readonly UpdateActionStatusUpdateAction Complete = new("complete");

    public static readonly UpdateActionStatusUpdateAction Scheduling = new("scheduling");

    public static readonly UpdateActionStatusUpdateAction Scheduled = new("scheduled");

    public static readonly UpdateActionStatusUpdateAction NotApplicable = new("not-applicable");

    public TResult Match<TResult>(Func<TResult> onNotApplied,
        Func<TResult> onWaitingToStart,
        Func<TResult> onInProgress,
        Func<TResult> onStopping,
        Func<TResult> onStopped,
        Func<TResult> onComplete,
        Func<TResult> onScheduling,
        Func<TResult> onScheduled,
        Func<TResult> onNotApplicable,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NotApplied => onNotApplied(),
            _ when this == WaitingToStart => onWaitingToStart(),
            _ when this == InProgress => onInProgress(),
            _ when this == Stopping => onStopping(),
            _ when this == Stopped => onStopped(),
            _ when this == Complete => onComplete(),
            _ when this == Scheduling => onScheduling(),
            _ when this == Scheduled => onScheduled(),
            _ when this == NotApplicable => onNotApplicable(),
            _ => otherwise(Value)
        };

    public void Match(Action onNotApplied,
        Action onWaitingToStart,
        Action onInProgress,
        Action onStopping,
        Action onStopped,
        Action onComplete,
        Action onScheduling,
        Action onScheduled,
        Action onNotApplicable,
        Action<string> otherwise)
    {
        if (this == NotApplied) onNotApplied();
        else if (this == WaitingToStart) onWaitingToStart();
        else if (this == InProgress) onInProgress();
        else if (this == Stopping) onStopping();
        else if (this == Stopped) onStopped();
        else if (this == Complete) onComplete();
        else if (this == Scheduling) onScheduling();
        else if (this == Scheduled) onScheduled();
        else if (this == NotApplicable) onNotApplicable();
        else otherwise(Value);
    }
}
