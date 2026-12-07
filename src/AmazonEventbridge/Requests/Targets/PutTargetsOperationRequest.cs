using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Targets;

/// <summary>
/// The inputs of the PutTargets operation.
/// </summary>
public sealed record PutTargetsOperationRequest
{
    public required XAmzTargetPutTargets XAmzTarget { get; init; }
}
