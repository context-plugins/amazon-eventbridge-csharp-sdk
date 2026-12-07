using System.Net.Http;
using AmazonEventbridge.Api;
using AmazonEventbridge.Core;
using AmazonEventbridge.Core.Configuration;
using AmazonEventbridge.Core.Logging;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon EventBridge. 5 operation(s).
/// </summary>
public sealed class AmazonEventbridgeClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonEventbridgeClient(HttpClient httpClient, AmazonEventbridgeClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonEventbridgeClient/2015-10-07 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2015-10-07"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_EVENTBRIDGE_LOG"),
            "AmazonEventbridgeClient",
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

    public ApiDestinationApi ApiDestinationApi => field ??= new ApiDestinationApi(_rawClient, _server, _auth);

    public Archives Archives => field ??= new Archives(_rawClient, _server, _auth);

    public ConnectionApi ConnectionApi => field ??= new ConnectionApi(_rawClient, _server, _auth);

    public EndpointApi EndpointApi => field ??= new EndpointApi(_rawClient, _server, _auth);

    public EventBusApi EventBusApi => field ??= new EventBusApi(_rawClient, _server, _auth);

    public EventBuses EventBuses => field ??= new EventBuses(_rawClient, _server, _auth);

    public Events Events => field ??= new Events(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public PartnerEventSourceApi PartnerEventSourceApi =>
        field ??= new PartnerEventSourceApi(_rawClient, _server, _auth);

    public ReplayApi ReplayApi => field ??= new ReplayApi(_rawClient, _server, _auth);

    public Rules Rules => field ??= new Rules(_rawClient, _server, _auth);

    public Targets Targets => field ??= new Targets(_rawClient, _server, _auth);
}
