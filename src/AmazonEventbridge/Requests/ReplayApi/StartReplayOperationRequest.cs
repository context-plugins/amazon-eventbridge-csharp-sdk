using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ReplayApi;

/// <summary>
/// The inputs of the StartReplay operation.
/// </summary>
public sealed record StartReplayOperationRequest
{
    public required XAmzTargetStartReplay XAmzTarget { get; init; }
}
