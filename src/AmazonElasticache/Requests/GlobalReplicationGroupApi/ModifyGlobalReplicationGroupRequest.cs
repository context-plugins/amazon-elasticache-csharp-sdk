using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.GlobalReplicationGroupApi;

/// <summary>
/// The inputs of the ModifyGlobalReplicationGroup operation.
/// </summary>
public sealed record ModifyGlobalReplicationGroupRequest
{
    public required ActionModifyGlobalReplicationGroupRequest Body { get; init; }
}
