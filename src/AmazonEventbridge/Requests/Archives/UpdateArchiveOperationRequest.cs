using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Archives;

/// <summary>
/// The inputs of the UpdateArchive operation.
/// </summary>
public sealed record UpdateArchiveOperationRequest
{
    public required XAmzTargetUpdateArchive XAmzTarget { get; init; }
}
