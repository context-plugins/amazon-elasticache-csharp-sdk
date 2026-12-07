using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.AmazonElasticacheApi;

/// <summary>
/// The inputs of the DescribeReplicationGroups operation.
/// </summary>
public sealed record DescribeReplicationGroupsRequest
{
    public required ActionDescribeReplicationGroupsRequest Body { get; init; }
}
