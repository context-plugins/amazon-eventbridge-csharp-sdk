using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the ListRuleNamesByTarget operation.
/// </summary>
public sealed record ListRuleNamesByTargetOperationRequest
{
    public required XAmzTargetListRuleNamesByTarget XAmzTarget { get; init; }
}
