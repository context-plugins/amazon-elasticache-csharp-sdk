using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserGroupApi;

/// <summary>
/// The inputs of the DeleteUserGroup operation.
/// </summary>
public sealed record DeleteUserGroupRequest
{
    public required ActionDeleteUserGroupRequest Body { get; init; }
}
