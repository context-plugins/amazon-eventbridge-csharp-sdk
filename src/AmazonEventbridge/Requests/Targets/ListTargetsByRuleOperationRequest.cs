using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Targets;

/// <summary>
/// The inputs of the ListTargetsByRule operation.
/// </summary>
public sealed record ListTargetsByRuleOperationRequest
{
    public required XAmzTargetAmazonEventBridgeTargetsApi XAmzTarget { get; init; }
}
