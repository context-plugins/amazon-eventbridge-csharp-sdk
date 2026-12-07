using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ApiDestinationApi;

/// <summary>
/// The inputs of the UpdateApiDestination operation.
/// </summary>
public sealed record UpdateApiDestinationOperationRequest
{
    public required XAmzTargetUpdateApiDestination XAmzTarget { get; init; }
}
