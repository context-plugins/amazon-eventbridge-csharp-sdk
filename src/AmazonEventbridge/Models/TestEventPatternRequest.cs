using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record TestEventPatternRequest
{
    /// <summary>
    /// The event pattern. For more information, see Events and Event Patterns in the Amazon EventBridge User Guide .
    /// </summary>
    [JsonPropertyName("EventPattern")]
    public required string EventPattern
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The event, in JSON format, to test against the event pattern. The JSON must follow the format specified in Amazon Web Services Events, and the following fields are mandatory: id account source time region resources detail-type
    /// </summary>
    [JsonPropertyName("Event")]
    public required string Event
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
