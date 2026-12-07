using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Rules;

/// <summary>
/// The inputs of the DescribeRule operation.
/// </summary>
public sealed record DescribeRuleOperationRequest
{
    public required XAmzTargetDescribeRule XAmzTarget { get; init; }
}
