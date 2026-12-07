using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheApi;

/// <summary>
/// The inputs of the DeleteServerlessCache operation.
/// </summary>
public sealed record DeleteServerlessCacheOperationRequest
{
    public required ActionDeleteServerlessCacheRequest Body { get; init; }
}
