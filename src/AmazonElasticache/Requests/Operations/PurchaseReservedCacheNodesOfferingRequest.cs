using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the PurchaseReservedCacheNodesOffering operation.
/// </summary>
public sealed record PurchaseReservedCacheNodesOfferingRequest
{
    public required ActionPurchaseReservedCacheNodesOfferingRequest Body { get; init; }
}
