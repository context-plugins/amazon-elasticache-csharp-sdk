using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserGroupApi;

/// <summary>
/// The inputs of the CreateUserGroup operation.
/// </summary>
public sealed record CreateUserGroupRequest
{
    public required ActionCreateUserGroupRequest Body { get; init; }
}
