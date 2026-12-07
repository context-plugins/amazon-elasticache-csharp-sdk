using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserApi;

/// <summary>
/// The inputs of the ModifyUser operation.
/// </summary>
public sealed record ModifyUserRequest
{
    public required ActionModifyUserRequest Body { get; init; }
}
