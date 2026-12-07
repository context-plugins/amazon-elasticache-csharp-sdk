using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserGroupApi;

/// <summary>
/// The inputs of the DescribeUserGroups operation.
/// </summary>
public sealed record DescribeUserGroupsRequest
{
    public required ActionDescribeUserGroupsRequest Body { get; init; }
}
