using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Indicates whether the user requires a password to authenticate.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum Password = new("password");

    public static readonly TypeEnum NoPassword = new("no-password");

    public static readonly TypeEnum Iam = new("iam");

    public TResult Match<TResult>(Func<TResult> onPassword,
        Func<TResult> onNoPassword,
        Func<TResult> onIam,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Password => onPassword(),
            _ when this == NoPassword => onNoPassword(),
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassword, Action onNoPassword, Action onIam, Action<string> otherwise)
    {
        if (this == Password) onPassword();
        else if (this == NoPassword) onNoPassword();
        else if (this == Iam) onIam();
        else otherwise(Value);
    }
}
