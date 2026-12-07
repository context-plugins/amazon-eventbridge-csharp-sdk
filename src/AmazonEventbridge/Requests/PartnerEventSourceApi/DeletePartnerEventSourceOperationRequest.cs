using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.PartnerEventSourceApi;

/// <summary>
/// The inputs of the DeletePartnerEventSource operation.
/// </summary>
public sealed record DeletePartnerEventSourceOperationRequest
{
    public required XAmzTargetDeletePartnerEventSource XAmzTarget { get; init; }
}
