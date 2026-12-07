using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.GlobalReplicationGroupApi;

/// <summary>
/// The inputs of the DescribeGlobalReplicationGroups operation.
/// </summary>
public sealed record DescribeGlobalReplicationGroupsRequest
{
    public required ActionDescribeGlobalReplicationGroupsRequest Body { get; init; }
}
