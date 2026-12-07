using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.EndpointApi;

/// <summary>
/// The inputs of the DescribeEndpoint operation.
/// </summary>
public sealed record DescribeEndpointOperationRequest
{
    public required XAmzTargetDescribeEndpoint XAmzTarget { get; init; }
}
