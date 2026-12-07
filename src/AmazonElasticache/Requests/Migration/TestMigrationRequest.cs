using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Migration;

/// <summary>
/// The inputs of the TestMigration operation.
/// </summary>
public sealed record TestMigrationRequest
{
    public required ActionTestMigrationRequest Body { get; init; }
}
