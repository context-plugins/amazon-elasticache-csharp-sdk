using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheApi;

/// <summary>
/// The inputs of the DescribeServerlessCaches operation.
/// </summary>
public sealed record DescribeServerlessCachesOperationRequest
{
    public required ActionDescribeServerlessCachesRequest Body { get; init; }
}
