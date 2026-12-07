using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the ListEventSources operation.
/// </summary>
public sealed record ListEventSourcesOperationRequest
{
    public required XAmzTargetListEventSources XAmzTarget { get; init; }
}
