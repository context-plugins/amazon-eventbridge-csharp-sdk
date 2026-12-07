using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBuses;

/// <summary>
/// The inputs of the ListEventBuses operation.
/// </summary>
public sealed record ListEventBusesOperationRequest
{
    public required XAmzTargetAmazonEventBridgeEventBusesApi XAmzTarget { get; init; }
}
