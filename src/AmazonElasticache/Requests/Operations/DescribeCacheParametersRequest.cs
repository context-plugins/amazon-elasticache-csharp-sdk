using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCacheParameters operation.
/// </summary>
public sealed record DescribeCacheParametersRequest
{
    public required ActionDescribeCacheParametersRequest Body { get; init; }
}
