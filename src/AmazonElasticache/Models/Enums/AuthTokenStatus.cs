using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// The auth token status
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthTokenStatus>))]
public sealed class AuthTokenStatus : OpenStringEnum<AuthTokenStatus>
{
    private AuthTokenStatus(string value) : base(value)
    {
    }

    public static readonly AuthTokenStatus Setting = new("SETTING");

    public static readonly AuthTokenStatus Rotating = new("ROTATING");

    public TResult Match<TResult>(Func<TResult> onSetting, Func<TResult> onRotating, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Setting => onSetting(),
            _ when this == Rotating => onRotating(),
            _ => otherwise(Value)
        };

    public void Match(Action onSetting, Action onRotating, Action<string> otherwise)
    {
        if (this == Setting) onSetting();
        else if (this == Rotating) onRotating();
        else otherwise(Value);
    }
}
