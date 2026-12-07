using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheSnapshotApi;

/// <summary>
/// The inputs of the DeleteServerlessCacheSnapshot operation.
/// </summary>
public sealed record DeleteServerlessCacheSnapshotOperationRequest
{
    public required ActionDeleteServerlessCacheSnapshotRequest Body { get; init; }
}
