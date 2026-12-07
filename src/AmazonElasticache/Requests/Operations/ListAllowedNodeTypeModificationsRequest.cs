using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the ListAllowedNodeTypeModifications operation.
/// </summary>
public sealed record ListAllowedNodeTypeModificationsRequest
{
    public required ActionListAllowedNodeTypeModificationsRequest Body { get; init; }
}
