using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.TagApi;

/// <summary>
/// The inputs of the AddTagsToResource operation.
/// </summary>
public sealed record AddTagsToResourceRequest
{
    public required ActionAddTagsToResourceRequest Body { get; init; }
}
