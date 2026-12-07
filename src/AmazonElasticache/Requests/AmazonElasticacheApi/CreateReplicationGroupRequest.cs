using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.AmazonElasticacheApi;

/// <summary>
/// The inputs of the CreateReplicationGroup operation.
/// </summary>
public sealed record CreateReplicationGroupRequest
{
    public required ActionCreateReplicationGroupRequest Body { get; init; }
}
