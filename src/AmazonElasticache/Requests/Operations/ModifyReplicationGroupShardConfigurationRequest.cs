using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the ModifyReplicationGroupShardConfiguration operation.
/// </summary>
public sealed record ModifyReplicationGroupShardConfigurationRequest
{
    public required ActionModifyReplicationGroupShardConfigurationRequest Body { get; init; }
}
