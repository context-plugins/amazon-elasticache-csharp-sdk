using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<UpdateActionStatus>))]
public sealed class UpdateActionStatus : OpenStringEnum<UpdateActionStatus>
{
    private UpdateActionStatus(string value) : base(value)
    {
    }

    public static readonly UpdateActionStatus NotApplied = new("not-applied");

    public static readonly UpdateActionStatus WaitingToStart = new("waiting-to-start");

    public static readonly UpdateActionStatus InProgress = new("in-progress");

    public static readonly UpdateActionStatus Stopping = new("stopping");

    public static readonly UpdateActionStatus Stopped = new("stopped");

    public static readonly UpdateActionStatus Complete = new("complete");

    public static readonly UpdateActionStatus Scheduling = new("scheduling");

    public static readonly UpdateActionStatus Scheduled = new("scheduled");

    public static readonly UpdateActionStatus NotApplicable = new("not-applicable");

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
