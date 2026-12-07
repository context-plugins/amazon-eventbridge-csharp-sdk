using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBusApi;

/// <summary>
/// The inputs of the CreateEventBus operation.
/// </summary>
public sealed record CreateEventBusOperationRequest
{
    public required XAmzTargetAmazonEventBridgeEventBusApi XAmzTarget { get; init; }
}
