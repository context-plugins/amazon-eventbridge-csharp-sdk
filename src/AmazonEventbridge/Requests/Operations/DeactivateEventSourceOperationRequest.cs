using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the DeactivateEventSource operation.
/// </summary>
public sealed record DeactivateEventSourceOperationRequest
{
    public required XAmzTargetDeactivateEventSource XAmzTarget { get; init; }
}
