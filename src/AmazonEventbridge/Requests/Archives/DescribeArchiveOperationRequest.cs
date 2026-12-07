using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Archives;

/// <summary>
/// The inputs of the DescribeArchive operation.
/// </summary>
public sealed record DescribeArchiveOperationRequest
{
    public required XAmzTargetDescribeArchive XAmzTarget { get; init; }
}
