using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.SnapshotApi;

/// <summary>
/// The inputs of the CreateSnapshot operation.
/// </summary>
public sealed record CreateSnapshotRequest
{
    public required ActionCreateSnapshotRequest Body { get; init; }
}
