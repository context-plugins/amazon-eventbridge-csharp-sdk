using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ConnectionApi;

/// <summary>
/// The inputs of the UpdateConnection operation.
/// </summary>
public sealed record UpdateConnectionOperationRequest
{
    public required XAmzTargetUpdateConnection XAmzTarget { get; init; }
}
