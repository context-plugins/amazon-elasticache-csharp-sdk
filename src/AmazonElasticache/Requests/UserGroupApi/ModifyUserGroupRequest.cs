using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserGroupApi;

/// <summary>
/// The inputs of the ModifyUserGroup operation.
/// </summary>
public sealed record ModifyUserGroupRequest
{
    public required ActionModifyUserGroupRequest Body { get; init; }
}
