using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Migration;

/// <summary>
/// The inputs of the StartMigration operation.
/// </summary>
public sealed record StartMigrationRequest
{
    public required ActionStartMigrationRequest Body { get; init; }
}
