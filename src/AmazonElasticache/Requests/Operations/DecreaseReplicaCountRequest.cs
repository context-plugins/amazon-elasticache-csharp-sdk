using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the DecreaseReplicaCount operation.
/// </summary>
public sealed record DecreaseReplicaCountRequest
{
    public required ActionDecreaseReplicaCountRequest Body { get; init; }
}
