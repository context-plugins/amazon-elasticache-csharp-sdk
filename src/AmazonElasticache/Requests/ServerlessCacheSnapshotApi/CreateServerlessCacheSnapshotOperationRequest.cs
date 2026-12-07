using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheSnapshotApi;

/// <summary>
/// The inputs of the CreateServerlessCacheSnapshot operation.
/// </summary>
public sealed record CreateServerlessCacheSnapshotOperationRequest
{
    public required ActionCreateServerlessCacheSnapshotRequest Body { get; init; }
}
