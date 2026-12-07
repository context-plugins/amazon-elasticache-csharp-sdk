using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserApi;

/// <summary>
/// The inputs of the CreateUser operation.
/// </summary>
public sealed record CreateUserRequest
{
    public required ActionCreateUserRequest Body { get; init; }
}
