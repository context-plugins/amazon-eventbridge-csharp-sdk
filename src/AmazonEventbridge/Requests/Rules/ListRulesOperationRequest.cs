using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Rules;

/// <summary>
/// The inputs of the ListRules operation.
/// </summary>
public sealed record ListRulesOperationRequest
{
    public required XAmzTargetListRules XAmzTarget { get; init; }
}
