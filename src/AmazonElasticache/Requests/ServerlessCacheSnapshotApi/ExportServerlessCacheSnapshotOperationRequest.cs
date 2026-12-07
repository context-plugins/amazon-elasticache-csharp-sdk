using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.ServerlessCacheSnapshotApi;

/// <summary>
/// The inputs of the ExportServerlessCacheSnapshot operation.
/// </summary>
public sealed record ExportServerlessCacheSnapshotOperationRequest
{
    public required ActionExportServerlessCacheSnapshotRequest Body { get; init; }
}
