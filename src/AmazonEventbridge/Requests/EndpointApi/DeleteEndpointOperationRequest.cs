using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EndpointApi;

/// <summary>
/// The inputs of the DeleteEndpoint operation.
/// </summary>
public sealed record DeleteEndpointOperationRequest
{
    public required XAmzTargetDeleteEndpoint XAmzTarget { get; init; }
}
