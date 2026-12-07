using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ApiDestinationApi;

/// <summary>
/// The inputs of the ListApiDestinations operation.
/// </summary>
public sealed record ListApiDestinationsOperationRequest
{
    public required XAmzTargetListApiDestinations XAmzTarget { get; init; }
}
