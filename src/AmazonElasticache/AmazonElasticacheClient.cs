using System.Net.Http;
using AmazonElasticache.Api;
using AmazonElasticache.Core;
using AmazonElasticache.Core.Configuration;
using AmazonElasticache.Core.Logging;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon ElastiCache. 5 operation(s).
/// </summary>
public sealed class AmazonElasticacheClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonElasticacheClient(HttpClient httpClient, AmazonElasticacheClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonElasticacheClient/2015-02-02 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-02-02"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_ELASTICACHE_LOG"),
            "AmazonElasticacheClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AmazonElasticacheApi AmazonElasticacheApi => field ??= new AmazonElasticacheApi(_rawClient, _server, _auth);

    public CacheParameterGroupApi CacheParameterGroupApi =>
        field ??= new CacheParameterGroupApi(_rawClient, _server, _auth);

    public CacheSecurityGroupApi CacheSecurityGroupApi =>
        field ??= new CacheSecurityGroupApi(_rawClient, _server, _auth);

    public CacheSubnetGroupApi CacheSubnetGroupApi => field ??= new CacheSubnetGroupApi(_rawClient, _server, _auth);

    public GlobalReplicationGroupApi GlobalReplicationGroupApi =>
        field ??= new GlobalReplicationGroupApi(_rawClient, _server, _auth);

    public Migration Migration => field ??= new Migration(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ServerlessCacheApi ServerlessCacheApi => field ??= new ServerlessCacheApi(_rawClient, _server, _auth);

    public ServerlessCacheSnapshotApi ServerlessCacheSnapshotApi =>
        field ??= new ServerlessCacheSnapshotApi(_rawClient, _server, _auth);

    public SnapshotApi SnapshotApi => field ??= new SnapshotApi(_rawClient, _server, _auth);

    public TagApi TagApi => field ??= new TagApi(_rawClient, _server, _auth);

    public UpdateActionApi UpdateActionApi => field ??= new UpdateActionApi(_rawClient, _server, _auth);

    public UserApi UserApi => field ??= new UserApi(_rawClient, _server, _auth);

    public UserGroupApi UserGroupApi => field ??= new UserGroupApi(_rawClient, _server, _auth);
}
