using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EventBusApi;

/// <summary>
/// The inputs of the DescribeEventBus operation.
/// </summary>
public sealed record DescribeEventBusOperationRequest
{
    public required XAmzTargetDescribeEventBus XAmzTarget { get; init; }
}
