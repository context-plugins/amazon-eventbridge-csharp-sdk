using System;
using System.Diagnostics.CodeAnalysis;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Core.Exceptions;

public class SdkConnectionException(string message, Exception? innerException = null)
    : SdkException(message, innerException)
{
    [SetsRequiredMembers]
    internal SdkConnectionException(CallContext call, string message, Exception innerException)
        : this(message, innerException)
    {
        Method = call.Method;
        RequestUri = call.RequestUri;
    }
}
