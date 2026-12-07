using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// Specifies whether to propagate the tags from the task definition to the task. If no value is specified, the tags are not propagated. Tags can only be propagated to the task during task creation. To add tags to a task after task creation, use the TagResource API action.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PropagateTags>))]
public sealed class PropagateTags : OpenStringEnum<PropagateTags>
{
    private PropagateTags(string value) : base(value)
    {
    }

    public static readonly PropagateTags TaskDefinition = new("TASK_DEFINITION");

    public TResult Match<TResult>(Func<TResult> onTaskDefinition, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TaskDefinition => onTaskDefinition(),
            _ => otherwise(Value)
        };

    public void Match(Action onTaskDefinition, Action<string> otherwise)
    {
        if (this == TaskDefinition) onTaskDefinition();
        else otherwise(Value);
    }
}
