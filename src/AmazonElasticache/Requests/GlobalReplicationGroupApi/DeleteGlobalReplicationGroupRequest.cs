using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.GlobalReplicationGroupApi;

/// <summary>
/// The inputs of the DeleteGlobalReplicationGroup operation.
/// </summary>
public sealed record DeleteGlobalReplicationGroupRequest
{
    public required ActionDeleteGlobalReplicationGroupRequest Body { get; init; }
}
