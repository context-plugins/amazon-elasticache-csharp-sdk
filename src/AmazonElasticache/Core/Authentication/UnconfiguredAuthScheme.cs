using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonElasticache.Core.Exceptions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Core.Authentication;

internal sealed class UnconfiguredAuthScheme(string name) : IAuthScheme
{
    public string Name { get; } = name;

    public ValueTask<AuthOutcome> Apply(HttpRequestMessage request, CancellationToken cancellationToken) =>
        throw AuthSchemeException.Unconfigured(CallContext.For(request), MissingSchemes.Of([[Name]]));
}
