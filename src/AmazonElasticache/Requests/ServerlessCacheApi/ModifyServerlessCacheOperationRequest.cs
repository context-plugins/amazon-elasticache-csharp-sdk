using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheApi;

/// <summary>
/// The inputs of the ModifyServerlessCache operation.
/// </summary>
public sealed record ModifyServerlessCacheOperationRequest
{
    public required ActionModifyServerlessCacheRequest Body { get; init; }
}
