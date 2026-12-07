using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EndpointApi;

/// <summary>
/// The inputs of the UpdateEndpoint operation.
/// </summary>
public sealed record UpdateEndpointOperationRequest
{
    public required XAmzTargetUpdateEndpoint XAmzTarget { get; init; }
}
