using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the CompleteMigration operation.
/// </summary>
public sealed record CompleteMigrationRequest
{
    public required ActionCompleteMigrationRequest Body { get; init; }
}
