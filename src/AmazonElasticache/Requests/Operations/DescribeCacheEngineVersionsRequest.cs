using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCacheEngineVersions operation.
/// </summary>
public sealed record DescribeCacheEngineVersionsRequest
{
    public required ActionDescribeCacheEngineVersionsRequest Body { get; init; }
}
