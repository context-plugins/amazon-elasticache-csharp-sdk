using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.SnapshotApi;

/// <summary>
/// The inputs of the DeleteSnapshot operation.
/// </summary>
public sealed record DeleteSnapshotRequest
{
    public required ActionDeleteSnapshotRequest Body { get; init; }
}
