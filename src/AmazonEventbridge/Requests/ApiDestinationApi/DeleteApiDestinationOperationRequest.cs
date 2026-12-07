using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ApiDestinationApi;

/// <summary>
/// The inputs of the DeleteApiDestination operation.
/// </summary>
public sealed record DeleteApiDestinationOperationRequest
{
    public required XAmzTargetDeleteApiDestination XAmzTarget { get; init; }
}
