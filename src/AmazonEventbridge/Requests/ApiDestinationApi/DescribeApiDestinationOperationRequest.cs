using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ApiDestinationApi;

/// <summary>
/// The inputs of the DescribeApiDestination operation.
/// </summary>
public sealed record DescribeApiDestinationOperationRequest
{
    public required XAmzTargetDescribeApiDestination XAmzTarget { get; init; }
}
