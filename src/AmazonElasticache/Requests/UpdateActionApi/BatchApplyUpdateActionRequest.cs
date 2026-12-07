using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UpdateActionApi;

/// <summary>
/// The inputs of the BatchApplyUpdateAction operation.
/// </summary>
public sealed record BatchApplyUpdateActionRequest
{
    public required ActionBatchApplyUpdateActionRequest Body { get; init; }
}
