using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ConnectionApi;

/// <summary>
/// The inputs of the DeleteConnection operation.
/// </summary>
public sealed record DeleteConnectionOperationRequest
{
    public required XAmzTargetDeleteConnection XAmzTarget { get; init; }
}
