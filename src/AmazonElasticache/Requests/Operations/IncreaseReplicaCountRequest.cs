using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the IncreaseReplicaCount operation.
/// </summary>
public sealed record IncreaseReplicaCountRequest
{
    public required ActionIncreaseReplicaCountRequest Body { get; init; }
}
