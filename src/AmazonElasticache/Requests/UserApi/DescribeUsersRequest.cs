using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UserApi;

/// <summary>
/// The inputs of the DescribeUsers operation.
/// </summary>
public sealed record DescribeUsersRequest
{
    public required ActionDescribeUsersRequest Body { get; init; }
}
