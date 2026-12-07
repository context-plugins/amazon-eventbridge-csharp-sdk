using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EndpointApi;

/// <summary>
/// The inputs of the ListEndpoints operation.
/// </summary>
public sealed record ListEndpointsOperationRequest
{
    public required XAmzTargetListEndpoints XAmzTarget { get; init; }
}
