using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ConnectionApi;

/// <summary>
/// The inputs of the CreateConnection operation.
/// </summary>
public sealed record CreateConnectionOperationRequest
{
    public required XAmzTargetAmazonEventBridgeConnectionApi XAmzTarget { get; init; }
}
