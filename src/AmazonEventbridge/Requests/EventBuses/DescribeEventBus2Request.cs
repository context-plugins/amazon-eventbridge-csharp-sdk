using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBuses;

/// <summary>
/// The inputs of the DescribeEventBus2 operation.
/// </summary>
public sealed record DescribeEventBus2Request
{
    public required XAmzTargetDescribeEventBus XAmzTarget { get; init; }
}
