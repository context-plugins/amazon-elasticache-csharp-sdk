using System.Net.Http;

namespace AmazonElasticache.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
