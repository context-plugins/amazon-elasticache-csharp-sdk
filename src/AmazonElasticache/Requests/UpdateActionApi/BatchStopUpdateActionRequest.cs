using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UpdateActionApi;

/// <summary>
/// The inputs of the BatchStopUpdateAction operation.
/// </summary>
public sealed record BatchStopUpdateActionRequest
{
    public required ActionBatchStopUpdateActionRequest Body { get; init; }
}
