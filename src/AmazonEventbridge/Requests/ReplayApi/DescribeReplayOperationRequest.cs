using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ReplayApi;

/// <summary>
/// The inputs of the DescribeReplay operation.
/// </summary>
public sealed record DescribeReplayOperationRequest
{
    public required XAmzTargetDescribeReplay XAmzTarget { get; init; }
}
