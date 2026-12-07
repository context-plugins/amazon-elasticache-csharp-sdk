using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DeleteReplicationGroup operation.
/// </summary>
public sealed record DeleteReplicationGroupRequest
{
    public required ActionDeleteReplicationGroupRequest Body { get; init; }
}
