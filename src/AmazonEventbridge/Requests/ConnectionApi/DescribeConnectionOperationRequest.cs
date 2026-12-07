using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.ConnectionApi;

/// <summary>
/// The inputs of the DescribeConnection operation.
/// </summary>
public sealed record DescribeConnectionOperationRequest
{
    public required XAmzTargetDescribeConnection XAmzTarget { get; init; }
}
