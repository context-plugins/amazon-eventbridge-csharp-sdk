using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBuses;

/// <summary>
/// The inputs of the DeleteEventBus2 operation.
/// </summary>
public sealed record DeleteEventBus2Request
{
    public required XAmzTargetDeleteEventBus XAmzTarget { get; init; }
}
