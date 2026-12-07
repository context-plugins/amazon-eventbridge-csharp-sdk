using System.Net.Http;

namespace AmazonEventbridge.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
