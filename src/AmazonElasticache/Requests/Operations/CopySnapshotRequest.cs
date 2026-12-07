using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the CopySnapshot operation.
/// </summary>
public sealed record CopySnapshotRequest
{
    public required ActionCopySnapshotRequest Body { get; init; }
}
