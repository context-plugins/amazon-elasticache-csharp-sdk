using AmazonElasticache.Models;

namespace AmazonElasticache.Requests.Operations;

/// <summary>
/// The inputs of the TestFailover operation.
/// </summary>
public sealed record TestFailoverRequest
{
    public required ActionTestFailoverRequest Body { get; init; }
}
