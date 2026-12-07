using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EndpointApi;

/// <summary>
/// The inputs of the CreateEndpoint operation.
/// </summary>
public sealed record CreateEndpointOperationRequest
{
    public required XAmzTargetAmazonEventBridgeEndpointApi XAmzTarget { get; init; }
}
