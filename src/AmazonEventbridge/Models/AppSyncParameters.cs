using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record AppSyncParameters
{
    /// <summary>
    /// The GraphQL operation; that is, the query, mutation, or subscription to be parsed and executed by the GraphQL service. For more information, see Operations in the AppSync User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GraphQLOperation")]
    public string? GraphQlOperation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
