using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.PartnerEventSourceApi;

/// <summary>
/// The inputs of the ListPartnerEventSources operation.
/// </summary>
public sealed record ListPartnerEventSourcesOperationRequest
{
    public required XAmzTargetListPartnerEventSources XAmzTarget { get; init; }
}
