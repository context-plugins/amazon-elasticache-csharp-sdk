using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies the strategy to use to update the AUTH token. This parameter must be specified with the auth-token parameter. Possible values: ROTATE - default, if no update strategy is provided SET - allowed only after ROTATE DELETE - allowed only when transitioning to RBAC For more information, see Authenticating Users with AUTH
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthTokenUpdateStrategy>))]
public sealed class AuthTokenUpdateStrategy : OpenStringEnum<AuthTokenUpdateStrategy>
{
    private AuthTokenUpdateStrategy(string value) : base(value)
    {
    }

    public static readonly AuthTokenUpdateStrategy Set = new("SET");

    public static readonly AuthTokenUpdateStrategy Rotate = new("ROTATE");

    public static readonly AuthTokenUpdateStrategy Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onSet,
        Func<TResult> onRotate,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Set => onSet(),
            _ when this == Rotate => onRotate(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onSet, Action onRotate, Action onDelete, Action<string> otherwise)
    {
        if (this == Set) onSet();
        else if (this == Rotate) onRotate();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
