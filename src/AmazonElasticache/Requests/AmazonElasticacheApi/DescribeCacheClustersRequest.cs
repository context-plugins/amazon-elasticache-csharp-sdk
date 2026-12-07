using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.AmazonElasticacheApi;

/// <summary>
/// The inputs of the DescribeCacheClusters operation.
/// </summary>
public sealed record DescribeCacheClustersRequest
{
    public required ActionDescribeCacheClustersRequest Body { get; init; }
}
