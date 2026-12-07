using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the PutPartnerEvents operation.
/// </summary>
public sealed record PutPartnerEventsOperationRequest
{
    public required XAmzTargetPutPartnerEvents XAmzTarget { get; init; }
}
