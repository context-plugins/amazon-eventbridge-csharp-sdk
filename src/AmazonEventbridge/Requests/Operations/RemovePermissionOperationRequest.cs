using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the RemovePermission operation.
/// </summary>
public sealed record RemovePermissionOperationRequest
{
    public required XAmzTargetRemovePermission XAmzTarget { get; init; }
}
