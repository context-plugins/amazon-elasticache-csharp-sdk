using AmazonElasticache.Core;
using AmazonElasticache.Core.Authentication;
using AmazonElasticache.Core.Authentication.ApiKey;

namespace AmazonElasticache;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonElasticacheClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_ELASTICACHE_SIGV4"));
    }
}
