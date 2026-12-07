using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.PartnerEventSourceApi;

/// <summary>
/// The inputs of the CreatePartnerEventSource operation.
/// </summary>
public sealed record CreatePartnerEventSourceOperationRequest
{
    public required XAmzTargetAmazonEventBridgePartnerEventSourceApi XAmzTarget { get; init; }
}
