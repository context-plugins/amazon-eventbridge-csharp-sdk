using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Archives;

/// <summary>
/// The inputs of the DeleteArchive operation.
/// </summary>
public sealed record DeleteArchiveOperationRequest
{
    public required XAmzTargetDeleteArchive XAmzTarget { get; init; }
}
