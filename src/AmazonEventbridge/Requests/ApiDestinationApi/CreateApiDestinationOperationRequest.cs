using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ApiDestinationApi;

/// <summary>
/// The inputs of the CreateApiDestination operation.
/// </summary>
public sealed record CreateApiDestinationOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
