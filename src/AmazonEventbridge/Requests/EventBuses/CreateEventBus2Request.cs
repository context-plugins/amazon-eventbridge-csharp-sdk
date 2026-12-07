using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBuses;

/// <summary>
/// The inputs of the CreateEventBus2 operation.
/// </summary>
public sealed record CreateEventBus2Request
{
    public required XAmzTargetCreateEventBus XAmzTarget { get; init; }
}
