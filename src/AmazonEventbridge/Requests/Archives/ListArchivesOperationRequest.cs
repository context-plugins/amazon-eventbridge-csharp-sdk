using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Archives;

/// <summary>
/// The inputs of the ListArchives operation.
/// </summary>
public sealed record ListArchivesOperationRequest
{
    public required XAmzTargetListArchives XAmzTarget { get; init; }
}
