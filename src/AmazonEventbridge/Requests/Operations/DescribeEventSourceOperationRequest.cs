using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the DescribeEventSource operation.
/// </summary>
public sealed record DescribeEventSourceOperationRequest
{
    public required XAmzTargetDescribeEventSource XAmzTarget { get; init; }
}
