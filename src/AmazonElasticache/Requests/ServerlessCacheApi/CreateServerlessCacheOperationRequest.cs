using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheApi;

/// <summary>
/// The inputs of the CreateServerlessCache operation.
/// </summary>
public sealed record CreateServerlessCacheOperationRequest
{
    public required ActionCreateServerlessCacheRequest Body { get; init; }
}
