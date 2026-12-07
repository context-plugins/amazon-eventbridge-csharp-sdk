using AmazonEventbridge.Core;
using AmazonEventbridge.Core.Authentication;
using AmazonEventbridge.Core.Authentication.ApiKey;

namespace AmazonEventbridge;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonEventbridgeClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_EVENTBRIDGE_SIGV4"));
    }
}
