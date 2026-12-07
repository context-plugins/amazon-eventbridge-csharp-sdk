using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Rules;

/// <summary>
/// The inputs of the PutRule operation.
/// </summary>
public sealed record PutRuleOperationRequest
{
    public required XAmzTargetPutRule XAmzTarget { get; init; }
}
