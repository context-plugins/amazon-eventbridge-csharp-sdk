using System;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Enum;

namespace AmazonEventbridge.Models.Enums;

/// <summary>
/// Specifies the launch type on which your task is running. The launch type that you specify here must match one of the launch type (compatibilities) of the target task. The FARGATE value is supported only in the Regions where Fargate with Amazon ECS is supported. For more information, see Fargate on Amazon ECS in the Amazon Elastic Container Service Developer Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LaunchType>))]
public sealed class LaunchType : OpenStringEnum<LaunchType>
{
    private LaunchType(string value) : base(value)
    {
    }

    public static readonly LaunchType Ec2 = new("EC2");

    public static readonly LaunchType Fargate = new("FARGATE");

    public static readonly LaunchType External = new("EXTERNAL");

    public TResult Match<TResult>(Func<TResult> onEc2,
        Func<TResult> onFargate,
        Func<TResult> onExternal,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == Fargate => onFargate(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2, Action onFargate, Action onExternal, Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == Fargate) onFargate();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
