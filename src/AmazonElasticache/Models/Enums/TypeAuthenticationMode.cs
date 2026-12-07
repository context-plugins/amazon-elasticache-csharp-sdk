using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Enum;

namespace AmazonElasticache.Models.Enums;

/// <summary>
/// Specifies the authentication type. Possible options are IAM authentication, password and no password.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeAuthenticationMode>))]
public sealed class TypeAuthenticationMode : OpenStringEnum<TypeAuthenticationMode>
{
    private TypeAuthenticationMode(string value) : base(value)
    {
    }

    public static readonly TypeAuthenticationMode Password = new("password");

    public static readonly TypeAuthenticationMode NoPasswordRequired = new("no-password-required");

    public static readonly TypeAuthenticationMode Iam = new("iam");

    public TResult Match<TResult>(Func<TResult> onPassword,
        Func<TResult> onNoPasswordRequired,
        Func<TResult> onIam,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Password => onPassword(),
            _ when this == NoPasswordRequired => onNoPasswordRequired(),
            _ when this == Iam => onIam(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassword, Action onNoPasswordRequired, Action onIam, Action<string> otherwise)
    {
        if (this == Password) onPassword();
        else if (this == NoPasswordRequired) onNoPasswordRequired();
        else if (this == Iam) onIam();
        else otherwise(Value);
    }
}
