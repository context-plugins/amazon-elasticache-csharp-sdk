using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.SnapshotApi;

/// <summary>
/// The inputs of the DescribeSnapshots operation.
/// </summary>
public sealed record DescribeSnapshotsRequest
{
    public required ActionDescribeSnapshotsRequest Body { get; init; }
}
