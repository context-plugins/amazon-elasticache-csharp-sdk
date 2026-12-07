using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.UpdateActionApi;

/// <summary>
/// The inputs of the DescribeUpdateActions operation.
/// </summary>
public sealed record DescribeUpdateActionsRequest
{
    public required ActionDescribeUpdateActionsRequest Body { get; init; }
}
