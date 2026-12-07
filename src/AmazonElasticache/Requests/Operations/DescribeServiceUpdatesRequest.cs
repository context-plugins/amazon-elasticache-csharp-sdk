using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DescribeServiceUpdates operation.
/// </summary>
public sealed record DescribeServiceUpdatesRequest
{
    public required ActionDescribeServiceUpdatesRequest Body { get; init; }
}
