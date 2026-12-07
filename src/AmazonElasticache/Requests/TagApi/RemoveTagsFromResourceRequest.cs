using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.TagApi;

/// <summary>
/// The inputs of the RemoveTagsFromResource operation.
/// </summary>
public sealed record RemoveTagsFromResourceRequest
{
    public required ActionRemoveTagsFromResourceRequest Body { get; init; }
}
