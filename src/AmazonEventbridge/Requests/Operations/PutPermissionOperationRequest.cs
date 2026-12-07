using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the PutPermission operation.
/// </summary>
public sealed record PutPermissionOperationRequest
{
    public required XAmzTargetPutPermission XAmzTarget { get; init; }
}
