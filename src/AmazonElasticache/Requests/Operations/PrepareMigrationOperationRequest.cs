using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the PrepareMigration operation.
/// </summary>
public sealed record PrepareMigrationOperationRequest
{
    public required ActionPrepareMigrationRequest Body { get; init; }
}
