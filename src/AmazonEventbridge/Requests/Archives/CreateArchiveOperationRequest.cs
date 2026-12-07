using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Archives;

/// <summary>
/// The inputs of the CreateArchive operation.
/// </summary>
public sealed record CreateArchiveOperationRequest
{
    public required XAmzTargetAmazonEventBridgeArchivesApi XAmzTarget { get; init; }
}
