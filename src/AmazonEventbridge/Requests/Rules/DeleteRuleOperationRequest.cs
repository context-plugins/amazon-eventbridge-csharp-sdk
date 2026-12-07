using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Rules;

/// <summary>
/// The inputs of the DeleteRule operation.
/// </summary>
public sealed record DeleteRuleOperationRequest
{
    public required XAmzTargetAmazonEventBridgeRulesApi XAmzTarget { get; init; }
}
