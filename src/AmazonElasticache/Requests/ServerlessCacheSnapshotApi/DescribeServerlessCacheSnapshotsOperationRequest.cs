using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheSnapshotApi;

/// <summary>
/// The inputs of the DescribeServerlessCacheSnapshots operation.
/// </summary>
public sealed record DescribeServerlessCacheSnapshotsOperationRequest
{
    public required ActionDescribeServerlessCacheSnapshotsRequest Body { get; init; }
}
