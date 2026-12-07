using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ConnectionApi;

/// <summary>
/// The inputs of the ListConnections operation.
/// </summary>
public sealed record ListConnectionsOperationRequest
{
    public required XAmzTargetListConnections XAmzTarget { get; init; }
}
