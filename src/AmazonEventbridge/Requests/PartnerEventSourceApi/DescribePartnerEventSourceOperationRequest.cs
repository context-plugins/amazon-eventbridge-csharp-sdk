using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.PartnerEventSourceApi;

/// <summary>
/// The inputs of the DescribePartnerEventSource operation.
/// </summary>
public sealed record DescribePartnerEventSourceOperationRequest
{
    public required XAmzTargetDescribePartnerEventSource XAmzTarget { get; init; }
}
