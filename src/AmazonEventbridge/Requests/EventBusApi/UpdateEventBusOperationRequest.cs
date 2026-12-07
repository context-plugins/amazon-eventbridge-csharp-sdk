using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBusApi;

/// <summary>
/// The inputs of the UpdateEventBus operation.
/// </summary>
public sealed record UpdateEventBusOperationRequest
{
    public required XAmzTargetUpdateEventBus XAmzTarget { get; init; }
}
