using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ReplayApi;

/// <summary>
/// The inputs of the ListReplays operation.
/// </summary>
public sealed record ListReplaysOperationRequest
{
    public required XAmzTargetListReplays XAmzTarget { get; init; }
}
