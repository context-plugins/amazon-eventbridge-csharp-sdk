using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Events;

/// <summary>
/// The inputs of the PutEvents operation.
/// </summary>
public sealed record PutEventsOperationRequest
{
    public required XAmzTargetAmazonEventBridgeEventsApi XAmzTarget { get; init; }
}
