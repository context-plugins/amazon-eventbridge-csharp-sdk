using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ReplayApi;

/// <summary>
/// The inputs of the CancelReplay operation.
/// </summary>
public sealed record CancelReplayOperationRequest
{
    public required XAmzTargetAmazonEventBridgeReplayApi XAmzTarget { get; init; }
}
