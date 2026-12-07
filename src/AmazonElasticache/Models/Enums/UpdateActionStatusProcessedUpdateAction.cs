using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The status of the update action on the Valkey or Redis OSS cluster
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UpdateActionStatusProcessedUpdateAction>))]
public sealed class UpdateActionStatusProcessedUpdateAction : OpenStringEnum<UpdateActionStatusProcessedUpdateAction>
{
    private UpdateActionStatusProcessedUpdateAction(string value) : base(value)
    {
    }

    public static readonly UpdateActionStatusProcessedUpdateAction NotApplied = new("not-applied");

    public static readonly UpdateActionStatusProcessedUpdateAction WaitingToStart = new("waiting-to-start");

    public static readonly UpdateActionStatusProcessedUpdateAction InProgress = new("in-progress");

    public static readonly UpdateActionStatusProcessedUpdateAction Stopping = new("stopping");

    public static readonly UpdateActionStatusProcessedUpdateAction Stopped = new("stopped");

    public static readonly UpdateActionStatusProcessedUpdateAction Complete = new("complete");

    public static readonly UpdateActionStatusProcessedUpdateAction Scheduling = new("scheduling");

    public static readonly UpdateActionStatusProcessedUpdateAction Scheduled = new("scheduled");

    public static readonly UpdateActionStatusProcessedUpdateAction NotApplicable = new("not-applicable");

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
