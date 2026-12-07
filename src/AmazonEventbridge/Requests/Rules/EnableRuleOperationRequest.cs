using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Rules;

/// <summary>
/// The inputs of the EnableRule operation.
/// </summary>
public sealed record EnableRuleOperationRequest
{
    public required XAmzTargetEnableRule XAmzTarget { get; init; }
}
