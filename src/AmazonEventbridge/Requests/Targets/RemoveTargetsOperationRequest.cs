using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Targets;

/// <summary>
/// The inputs of the RemoveTargets operation.
/// </summary>
public sealed record RemoveTargetsOperationRequest
{
    public required XAmzTargetRemoveTargets XAmzTarget { get; init; }
}
