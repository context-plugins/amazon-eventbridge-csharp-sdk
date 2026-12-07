using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the ActivateEventSource operation.
/// </summary>
public sealed record ActivateEventSourceOperationRequest
{
    public required XAmzTargetAmazonEventBridgeOperationsApi XAmzTarget { get; init; }
}
