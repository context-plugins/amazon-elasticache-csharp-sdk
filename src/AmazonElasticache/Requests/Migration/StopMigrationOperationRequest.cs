using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Migration;

/// <summary>
/// The inputs of the StopMigration operation.
/// </summary>
public sealed record StopMigrationOperationRequest
{
    public required ActionStopMigrationRequest Body { get; init; }
}
