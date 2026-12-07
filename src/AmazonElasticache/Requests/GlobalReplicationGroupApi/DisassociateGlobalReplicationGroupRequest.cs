using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.GlobalReplicationGroupApi;

/// <summary>
/// The inputs of the DisassociateGlobalReplicationGroup operation.
/// </summary>
public sealed record DisassociateGlobalReplicationGroupRequest
{
    public required ActionDisassociateGlobalReplicationGroupRequest Body { get; init; }
}
