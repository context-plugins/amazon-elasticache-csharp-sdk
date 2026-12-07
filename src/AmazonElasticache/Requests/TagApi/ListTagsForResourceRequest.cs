using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.TagApi;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    public required ActionListTagsForResourceRequest Body { get; init; }
}
