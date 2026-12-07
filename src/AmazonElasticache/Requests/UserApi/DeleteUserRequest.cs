using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserApi;

/// <summary>
/// The inputs of the DeleteUser operation.
/// </summary>
public sealed record DeleteUserRequest
{
    public required ActionDeleteUserRequest Body { get; init; }
}
