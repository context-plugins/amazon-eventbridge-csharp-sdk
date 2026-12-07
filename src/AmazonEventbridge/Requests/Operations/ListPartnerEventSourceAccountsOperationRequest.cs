using AmazonEventbridge.Models.Enums;

namespace AmazonEventbridge.Requests.Operations;

/// <summary>
/// The inputs of the ListPartnerEventSourceAccounts operation.
/// </summary>
public sealed record ListPartnerEventSourceAccountsOperationRequest
{
    public required XAmzTargetListPartnerEventSourceAccounts XAmzTarget { get; init; }
}
