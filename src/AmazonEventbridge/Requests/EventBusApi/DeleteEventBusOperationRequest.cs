using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBusApi;

/// <summary>
/// The inputs of the DeleteEventBus operation.
/// </summary>
public sealed record DeleteEventBusOperationRequest
{
    public required XAmzTargetDeleteEventBus XAmzTarget { get; init; }
}
