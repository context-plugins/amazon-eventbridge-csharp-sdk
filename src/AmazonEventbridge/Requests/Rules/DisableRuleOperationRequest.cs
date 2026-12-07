using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Rules;

/// <summary>
/// The inputs of the DisableRule operation.
/// </summary>
public sealed record DisableRuleOperationRequest
{
    public required XAmzTargetDisableRule XAmzTarget { get; init; }
}
