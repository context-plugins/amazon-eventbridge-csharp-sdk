using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the TestEventPattern operation.
/// </summary>
public sealed record TestEventPatternOperationRequest
{
    public required XAmzTargetTestEventPattern XAmzTarget { get; init; }
}
