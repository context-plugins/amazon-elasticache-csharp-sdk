using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the CopyServerlessCacheSnapshot operation.
/// </summary>
public sealed record CopyServerlessCacheSnapshotOperationRequest
{
    public required ActionCopyServerlessCacheSnapshotRequest Body { get; init; }
}
