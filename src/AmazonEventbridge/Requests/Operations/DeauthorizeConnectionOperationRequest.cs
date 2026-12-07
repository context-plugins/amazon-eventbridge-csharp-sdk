using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the DeauthorizeConnection operation.
/// </summary>
public sealed record DeauthorizeConnectionOperationRequest
{
    public required XAmzTargetDeauthorizeConnection XAmzTarget { get; init; }
}
