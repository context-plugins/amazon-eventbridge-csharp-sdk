using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record CreateConnectionBasicAuthRequestParameters
{
    /// <summary>
    /// The user name to use for Basic authorization.
    /// </summary>
    [JsonPropertyName("Username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The password associated with the user name to use for Basic authorization.
    /// </summary>
    [JsonPropertyName("Password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
