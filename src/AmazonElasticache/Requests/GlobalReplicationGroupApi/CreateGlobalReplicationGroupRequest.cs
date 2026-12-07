using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.GlobalReplicationGroupApi;

/// <summary>
/// The inputs of the CreateGlobalReplicationGroup operation.
/// </summary>
public sealed record CreateGlobalReplicationGroupRequest
{
    public required ActionCreateGlobalReplicationGroupRequest Body { get; init; }
}
