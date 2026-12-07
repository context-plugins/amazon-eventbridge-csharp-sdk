# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonEventbridgeClient](src/AmazonEventbridge/AmazonEventbridgeClient.cs)

## ApiDestinationApi

> Source: [ApiDestinationApi](src/AmazonEventbridge/Api/ApiDestinationApi.cs)

<details>
<summary><code>Task CreateApiDestination(CreateApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an API destination, which is an HTTP invocation endpoint configured as a target for events. API destinations do not support private destinations, such as interface VPC endpoints. For more information, see API destinations in the EventBridge User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApiDestinationApi.CreateApiDestination(new CreateApiDestinationOperationRequest
    {
        XAmzTarget = XAmzTarget.AwsEventsCreateApiDestination,
    });
}
catch (ApiException<CreateApiDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateApiDestinationOperationRequest](src/AmazonEventbridge/Requests/ApiDestinationApi/CreateApiDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreateApiDestinationError](src/AmazonEventbridge/Errors/CreateApiDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteApiDestination(DeleteApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified API destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApiDestinationApi.DeleteApiDestination(new DeleteApiDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteApiDestination.AwsEventsDeleteApiDestination,
    });
}
catch (ApiException<DeleteApiDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteApiDestinationOperationRequest](src/AmazonEventbridge/Requests/ApiDestinationApi/DeleteApiDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteApiDestinationError](src/AmazonEventbridge/Errors/DeleteApiDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeApiDestination(DescribeApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an API destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApiDestinationApi.DescribeApiDestination(new DescribeApiDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeApiDestination.AwsEventsDescribeApiDestination,
    });
}
catch (ApiException<DescribeApiDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeApiDestinationOperationRequest](src/AmazonEventbridge/Requests/ApiDestinationApi/DescribeApiDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeApiDestinationError](src/AmazonEventbridge/Errors/DescribeApiDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListApiDestinations(ListApiDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of API destination in the account in the current Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApiDestinationApi.ListApiDestinations(new ListApiDestinationsOperationRequest
    {
        XAmzTarget = XAmzTargetListApiDestinations.AwsEventsListApiDestinations,
    });
}
catch (ApiException<ListApiDestinationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListApiDestinationsOperationRequest](src/AmazonEventbridge/Requests/ApiDestinationApi/ListApiDestinationsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListApiDestinationsError](src/AmazonEventbridge/Errors/ListApiDestinationsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateApiDestination(UpdateApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an API destination.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ApiDestinationApi.UpdateApiDestination(new UpdateApiDestinationOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateApiDestination.AwsEventsUpdateApiDestination,
    });
}
catch (ApiException<UpdateApiDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateApiDestinationOperationRequest](src/AmazonEventbridge/Requests/ApiDestinationApi/UpdateApiDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[UpdateApiDestinationError](src/AmazonEventbridge/Errors/UpdateApiDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Archives

> Source: [Archives](src/AmazonEventbridge/Api/Archives.cs)

<details>
<summary><code>Task CreateArchive(CreateArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates an archive of events with the specified settings. When you create an archive, incoming events might not immediately start being sent to the archive. Allow a short period of time for changes to take effect. If you do not specify a pattern to filter events sent to the archive, all events are sent to the archive except replayed events. Replayed events are not sent to an archive. If you have specified that EventBridge use a customer managed key for encrypting the source event bus, we strongly recommend you also specify a customer managed key for any archives for the event bus as well. For more information, see Encrypting archives in the Amazon EventBridge User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Archives.CreateArchive(new CreateArchiveOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeArchivesApi.AwsEventsCreateArchive,
    });
}
catch (ApiException<CreateArchiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateArchiveOperationRequest](src/AmazonEventbridge/Requests/Archives/CreateArchiveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreateArchiveError](src/AmazonEventbridge/Errors/CreateArchiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteArchive(DeleteArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified archive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Archives.DeleteArchive(new DeleteArchiveOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteArchive.AwsEventsDeleteArchive,
    });
}
catch (ApiException<DeleteArchiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteArchiveOperationRequest](src/AmazonEventbridge/Requests/Archives/DeleteArchiveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteArchiveError](src/AmazonEventbridge/Errors/DeleteArchiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeArchive(DescribeArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about an archive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Archives.DescribeArchive(new DescribeArchiveOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeArchive.AwsEventsDescribeArchive,
    });
}
catch (ApiException<DescribeArchiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeArchiveOperationRequest](src/AmazonEventbridge/Requests/Archives/DescribeArchiveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeArchiveError](src/AmazonEventbridge/Errors/DescribeArchiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListArchives(ListArchivesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your archives. You can either list all the archives or you can provide a prefix to match to the archive names. Filter parameters are exclusive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Archives.ListArchives(new ListArchivesOperationRequest
    {
        XAmzTarget = XAmzTargetListArchives.AwsEventsListArchives,
    });
}
catch (ApiException<ListArchivesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListArchivesOperationRequest](src/AmazonEventbridge/Requests/Archives/ListArchivesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListArchivesError](src/AmazonEventbridge/Errors/ListArchivesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateArchive(UpdateArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified archive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Archives.UpdateArchive(new UpdateArchiveOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateArchive.AwsEventsUpdateArchive,
    });
}
catch (ApiException<UpdateArchiveError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateArchiveOperationRequest](src/AmazonEventbridge/Requests/Archives/UpdateArchiveOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[UpdateArchiveError](src/AmazonEventbridge/Errors/UpdateArchiveError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ConnectionApi

> Source: [ConnectionApi](src/AmazonEventbridge/Api/ConnectionApi.cs)

<details>
<summary><code>Task CreateConnection(CreateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a connection. A connection defines the authorization type and credentials to use for authorization with an API destination HTTP endpoint. For more information, see Connections for endpoint targets in the Amazon EventBridge User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ConnectionApi.CreateConnection(new CreateConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeConnectionApi.AwsEventsCreateConnection,
    });
}
catch (ApiException<CreateConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectionOperationRequest](src/AmazonEventbridge/Requests/ConnectionApi/CreateConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreateConnectionError](src/AmazonEventbridge/Errors/CreateConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteConnection(DeleteConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ConnectionApi.DeleteConnection(new DeleteConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteConnection.AwsEventsDeleteConnection,
    });
}
catch (ApiException<DeleteConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectionOperationRequest](src/AmazonEventbridge/Requests/ConnectionApi/DeleteConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectionError](src/AmazonEventbridge/Errors/DeleteConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeConnection(DescribeConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ConnectionApi.DescribeConnection(new DescribeConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeConnection.AwsEventsDescribeConnection,
    });
}
catch (ApiException<DescribeConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectionOperationRequest](src/AmazonEventbridge/Requests/ConnectionApi/DescribeConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectionError](src/AmazonEventbridge/Errors/DescribeConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListConnections(ListConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of connections from the account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ConnectionApi.ListConnections(new ListConnectionsOperationRequest
    {
        XAmzTarget = XAmzTargetListConnections.AwsEventsListConnections,
    });
}
catch (ApiException<ListConnectionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectionsOperationRequest](src/AmazonEventbridge/Requests/ConnectionApi/ListConnectionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListConnectionsError](src/AmazonEventbridge/Errors/ListConnectionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateConnection(UpdateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates settings for a connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ConnectionApi.UpdateConnection(new UpdateConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateConnection.AwsEventsUpdateConnection,
    });
}
catch (ApiException<UpdateConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectionOperationRequest](src/AmazonEventbridge/Requests/ConnectionApi/UpdateConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectionError](src/AmazonEventbridge/Errors/UpdateConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EndpointApi

> Source: [EndpointApi](src/AmazonEventbridge/Api/EndpointApi.cs)

<details>
<summary><code>Task CreateEndpoint(CreateEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a global endpoint. Global endpoints improve your application's availability by making it regional-fault tolerant. To do this, you define a primary and secondary Region with event buses in each Region. You also create a Amazon Route 53 health check that will tell EventBridge to route events to the secondary Region when an "unhealthy" state is encountered and events will be routed back to the primary Region when the health check reports a "healthy" state.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EndpointApi.CreateEndpoint(new CreateEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeEndpointApi.AwsEventsCreateEndpoint,
    });
}
catch (ApiException<CreateEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEndpointOperationRequest](src/AmazonEventbridge/Requests/EndpointApi/CreateEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreateEndpointError](src/AmazonEventbridge/Errors/CreateEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEndpoint(DeleteEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an existing global endpoint. For more information about global endpoints, see Making applications Regional-fault tolerant with global endpoints and event replication in the Amazon EventBridge User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EndpointApi.DeleteEndpoint(new DeleteEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteEndpoint.AwsEventsDeleteEndpoint,
    });
}
catch (ApiException<DeleteEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEndpointOperationRequest](src/AmazonEventbridge/Requests/EndpointApi/DeleteEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteEndpointError](src/AmazonEventbridge/Errors/DeleteEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpoint(DescribeEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Get the information about an existing global endpoint. For more information about global endpoints, see Making applications Regional-fault tolerant with global endpoints and event replication in the Amazon EventBridge User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EndpointApi.DescribeEndpoint(new DescribeEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpoint.AwsEventsDescribeEndpoint,
    });
}
catch (ApiException<DescribeEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointOperationRequest](src/AmazonEventbridge/Requests/EndpointApi/DescribeEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpointError](src/AmazonEventbridge/Errors/DescribeEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEndpoints(ListEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the global endpoints associated with this account. For more information about global endpoints, see Making applications Regional-fault tolerant with global endpoints and event replication in the Amazon EventBridge User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EndpointApi.ListEndpoints(new ListEndpointsOperationRequest
    {
        XAmzTarget = XAmzTargetListEndpoints.AwsEventsListEndpoints,
    });
}
catch (ApiException<ListEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEndpointsOperationRequest](src/AmazonEventbridge/Requests/EndpointApi/ListEndpointsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListEndpointsError](src/AmazonEventbridge/Errors/ListEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEndpoint(UpdateEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an existing endpoint. For more information about global endpoints, see Making applications Regional-fault tolerant with global endpoints and event replication in the Amazon EventBridge User Guide .

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EndpointApi.UpdateEndpoint(new UpdateEndpointOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEndpoint.AwsEventsUpdateEndpoint,
    });
}
catch (ApiException<UpdateEndpointError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEndpointOperationRequest](src/AmazonEventbridge/Requests/EndpointApi/UpdateEndpointOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[UpdateEndpointError](src/AmazonEventbridge/Errors/UpdateEndpointError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventBusApi

> Source: [EventBusApi](src/AmazonEventbridge/Api/EventBusApi.cs)

<details>
<summary><code>Task CreateEventBus(CreateEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new event bus within your account. This can be a custom event bus which you can use to receive events from your custom applications and services, or it can be a partner event bus which can be matched to a partner event source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBusApi.CreateEventBus(new CreateEventBusOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeEventBusApi.AwsEventsCreateEventBus,
    });
}
catch (ApiException<CreateEventBusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventBusOperationRequest](src/AmazonEventbridge/Requests/EventBusApi/CreateEventBusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreateEventBusError](src/AmazonEventbridge/Errors/CreateEventBusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventBus(DeleteEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified custom event bus or partner event bus. All rules associated with this event bus need to be deleted. You can't delete your account's default event bus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBusApi.DeleteEventBus(new DeleteEventBusOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteEventBus.AwsEventsDeleteEventBus,
    });
}
catch (ApiException<DeleteEventBusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventBusOperationRequest](src/AmazonEventbridge/Requests/EventBusApi/DeleteEventBusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteEventBusError](src/AmazonEventbridge/Errors/DeleteEventBusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventBus(DescribeEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays details about an event bus in your account. This can include the external Amazon Web Services accounts that are permitted to write events to your default event bus, and the associated policy. For custom event buses and partner event buses, it displays the name, ARN, policy, state, and creation time. To enable your account to receive events from other accounts on its default event bus, use PutPermission. For more information about partner event buses, see CreateEventBus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBusApi.DescribeEventBus(new DescribeEventBusOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventBus.AwsEventsDescribeEventBus,
    });
}
catch (ApiException<DescribeEventBusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventBusOperationRequest](src/AmazonEventbridge/Requests/EventBusApi/DescribeEventBusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeEventBusError](src/AmazonEventbridge/Errors/DescribeEventBusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEventBus(UpdateEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the specified event bus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBusApi.UpdateEventBus(new UpdateEventBusOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEventBus.AwsEventsUpdateEventBus,
    });
}
catch (ApiException<UpdateEventBusError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEventBusOperationRequest](src/AmazonEventbridge/Requests/EventBusApi/UpdateEventBusOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[UpdateEventBusError](src/AmazonEventbridge/Errors/UpdateEventBusError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## EventBuses

> Source: [EventBuses](src/AmazonEventbridge/Api/EventBuses.cs)

<details>
<summary><code>Task CreateEventBus2(CreateEventBus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new event bus within your account. This can be a custom event bus which you can use to receive events from your custom applications and services, or it can be a partner event bus which can be matched to a partner event source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBuses.CreateEventBus2(new CreateEventBus2Request
    {
        XAmzTarget = XAmzTargetCreateEventBus.AwsEventsCreateEventBus,
    });
}
catch (ApiException<CreateEventBus2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEventBus2Request](src/AmazonEventbridge/Requests/EventBuses/CreateEventBus2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreateEventBus2Error](src/AmazonEventbridge/Errors/CreateEventBus2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEventBus2(DeleteEventBus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified custom event bus or partner event bus. All rules associated with this event bus need to be deleted. You can't delete your account's default event bus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBuses.DeleteEventBus2(new DeleteEventBus2Request
    {
        XAmzTarget = XAmzTargetDeleteEventBus.AwsEventsDeleteEventBus,
    });
}
catch (ApiException<DeleteEventBus2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEventBus2Request](src/AmazonEventbridge/Requests/EventBuses/DeleteEventBus2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteEventBus2Error](src/AmazonEventbridge/Errors/DeleteEventBus2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventBus2(DescribeEventBus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays details about an event bus in your account. This can include the external Amazon Web Services accounts that are permitted to write events to your default event bus, and the associated policy. For custom event buses and partner event buses, it displays the name, ARN, policy, state, and creation time. To enable your account to receive events from other accounts on its default event bus, use PutPermission. For more information about partner event buses, see CreateEventBus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBuses.DescribeEventBus2(new DescribeEventBus2Request
    {
        XAmzTarget = XAmzTargetDescribeEventBus.AwsEventsDescribeEventBus,
    });
}
catch (ApiException<DescribeEventBus2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventBus2Request](src/AmazonEventbridge/Requests/EventBuses/DescribeEventBus2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeEventBus2Error](src/AmazonEventbridge/Errors/DescribeEventBus2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEventBuses(ListEventBusesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all the event buses in your account, including the default event bus, custom event buses, and partner event buses.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.EventBuses.ListEventBuses(new ListEventBusesOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeEventBusesApi.AwsEventsListEventBuses,
    });
}
catch (ApiException<ListEventBusesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventBusesOperationRequest](src/AmazonEventbridge/Requests/EventBuses/ListEventBusesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListEventBusesError](src/AmazonEventbridge/Errors/ListEventBusesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Events

> Source: [Events](src/AmazonEventbridge/Api/Events.cs)

<details>
<summary><code>Task PutEvents(PutEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Sends custom events to Amazon EventBridge so that they can be matched to rules. You can batch multiple event entries into one request for efficiency. However, the total entry size must be less than 1MB. You can calculate the entry size before you send the events. For more information, see Calculating PutEvents event entry size in the Amazon EventBridge User Guide . PutEvents accepts the data in JSON format. For the JSON number (integer) data type, the constraints are: a minimum value of -9,223,372,036,854,775,808 and a maximum value of 9,223,372,036,854,775,807. PutEvents will only process nested JSON up to 1000 levels deep.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Events.PutEvents(new PutEventsOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeEventsApi.AwsEventsPutEvents,
    });
}
catch (ApiException<PutEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutEventsOperationRequest](src/AmazonEventbridge/Requests/Events/PutEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[PutEventsError](src/AmazonEventbridge/Errors/PutEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonEventbridge/Api/Operations.cs)

<details>
<summary><code>Task ActivateEventSource(ActivateEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates a partner event source that has been deactivated. Once activated, your matching event bus will start receiving events from the event source.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ActivateEventSource(new ActivateEventSourceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeOperationsApi.AwsEventsActivateEventSource,
    });
}
catch (ApiException<ActivateEventSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ActivateEventSourceOperationRequest](src/AmazonEventbridge/Requests/Operations/ActivateEventSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ActivateEventSourceError](src/AmazonEventbridge/Errors/ActivateEventSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeactivateEventSource(DeactivateEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use this operation to temporarily stop receiving events from the specified partner event source. The matching event bus is not deleted. When you deactivate a partner event source, the source goes into PENDING state. If it remains in PENDING state for more than two weeks, it is deleted. To activate a deactivated partner event source, use ActivateEventSource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeactivateEventSource(new DeactivateEventSourceOperationRequest
    {
        XAmzTarget = XAmzTargetDeactivateEventSource.AwsEventsDeactivateEventSource,
    });
}
catch (ApiException<DeactivateEventSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeactivateEventSourceOperationRequest](src/AmazonEventbridge/Requests/Operations/DeactivateEventSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeactivateEventSourceError](src/AmazonEventbridge/Errors/DeactivateEventSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeauthorizeConnection(DeauthorizeConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes all authorization parameters from the connection. This lets you remove the secret from the connection so you can reuse it without having to create a new connection.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeauthorizeConnection(new DeauthorizeConnectionOperationRequest
    {
        XAmzTarget = XAmzTargetDeauthorizeConnection.AwsEventsDeauthorizeConnection,
    });
}
catch (ApiException<DeauthorizeConnectionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeauthorizeConnectionOperationRequest](src/AmazonEventbridge/Requests/Operations/DeauthorizeConnectionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeauthorizeConnectionError](src/AmazonEventbridge/Errors/DeauthorizeConnectionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEventSource(DescribeEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation lists details about a partner event source that is shared with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEventSource(new DescribeEventSourceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEventSource.AwsEventsDescribeEventSource,
    });
}
catch (ApiException<DescribeEventSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventSourceOperationRequest](src/AmazonEventbridge/Requests/Operations/DescribeEventSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeEventSourceError](src/AmazonEventbridge/Errors/DescribeEventSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEventSources(ListEventSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

You can use this to see all the partner event sources that have been shared with your Amazon Web Services account. For more information about partner event sources, see CreateEventBus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListEventSources(new ListEventSourcesOperationRequest
    {
        XAmzTarget = XAmzTargetListEventSources.AwsEventsListEventSources,
    });
}
catch (ApiException<ListEventSourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEventSourcesOperationRequest](src/AmazonEventbridge/Requests/Operations/ListEventSourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListEventSourcesError](src/AmazonEventbridge/Errors/ListEventSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPartnerEventSourceAccounts(ListPartnerEventSourceAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

An SaaS partner can use this operation to display the Amazon Web Services account ID that a particular partner event source name is associated with. This operation is not used by Amazon Web Services customers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListPartnerEventSourceAccounts(new ListPartnerEventSourceAccountsOperationRequest
    {
        XAmzTarget = XAmzTargetListPartnerEventSourceAccounts.AwsEventsListPartnerEventSourceAccounts,
    });
}
catch (ApiException<ListPartnerEventSourceAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPartnerEventSourceAccountsOperationRequest](src/AmazonEventbridge/Requests/Operations/ListPartnerEventSourceAccountsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListPartnerEventSourceAccountsError](src/AmazonEventbridge/Errors/ListPartnerEventSourceAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRuleNamesByTarget(ListRuleNamesByTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the rules for the specified target. You can see which of the rules in Amazon EventBridge can invoke a specific target in your account. The maximum number of results per page for requests is 100.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListRuleNamesByTarget(new ListRuleNamesByTargetOperationRequest
    {
        XAmzTarget = XAmzTargetListRuleNamesByTarget.AwsEventsListRuleNamesByTarget,
    });
}
catch (ApiException<ListRuleNamesByTargetError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRuleNamesByTargetOperationRequest](src/AmazonEventbridge/Requests/Operations/ListRuleNamesByTargetOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListRuleNamesByTargetError](src/AmazonEventbridge/Errors/ListRuleNamesByTargetError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Displays the tags associated with an EventBridge resource. In EventBridge, rules and event buses can be tagged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.AwsEventsListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonEventbridge/Requests/Operations/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonEventbridge/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutPartnerEvents(PutPartnerEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This is used by SaaS partners to write events to a customer's partner event bus. Amazon Web Services customers do not use this operation. For information on calculating event batch size, see Calculating EventBridge PutEvents event entry size in the EventBridge User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutPartnerEvents(new PutPartnerEventsOperationRequest
    {
        XAmzTarget = XAmzTargetPutPartnerEvents.AwsEventsPutPartnerEvents,
    });
}
catch (ApiException<PutPartnerEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPartnerEventsOperationRequest](src/AmazonEventbridge/Requests/Operations/PutPartnerEventsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[PutPartnerEventsError](src/AmazonEventbridge/Errors/PutPartnerEventsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutPermission(PutPermissionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Running PutPermission permits the specified Amazon Web Services account or Amazon Web Services organization to put events to the specified event bus. Amazon EventBridge rules in your account are triggered by these events arriving to an event bus in your account. For another account to send events to your account, that external account must have an EventBridge rule with your account's event bus as a target. To enable multiple Amazon Web Services accounts to put events to your event bus, run PutPermission once for each of these accounts. Or, if all the accounts are members of the same Amazon Web Services organization, you can run PutPermission once specifying Principal as "*" and specifying the Amazon Web Services organization ID in Condition, to grant permissions to all accounts in that organization. If you grant permissions using an organization, then accounts in that organization must specify a RoleArn with proper permissions when they use PutTarget to add your account's event bus as a target. For more information, see Sending and Receiving Events Between Amazon Web Services Accounts in the Amazon EventBridge User Guide. The permission policy on the event bus cannot exceed 10 KB i

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PutPermission(new PutPermissionOperationRequest
    {
        XAmzTarget = XAmzTargetPutPermission.AwsEventsPutPermission,
    });
}
catch (ApiException<PutPermissionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutPermissionOperationRequest](src/AmazonEventbridge/Requests/Operations/PutPermissionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[PutPermissionError](src/AmazonEventbridge/Errors/PutPermissionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemovePermission(RemovePermissionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes the permission of another Amazon Web Services account to be able to put events to the specified event bus. Specify the account to revoke by the StatementId value that you associated with the account when you granted it permission with PutPermission. You can find the StatementId by using DescribeEventBus.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RemovePermission(new RemovePermissionOperationRequest
    {
        XAmzTarget = XAmzTargetRemovePermission.AwsEventsRemovePermission,
    });
}
catch (ApiException<RemovePermissionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemovePermissionOperationRequest](src/AmazonEventbridge/Requests/Operations/RemovePermissionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[RemovePermissionError](src/AmazonEventbridge/Errors/RemovePermissionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Assigns one or more tags (key-value pairs) to the specified EventBridge resource. Tags can help you organize and categorize your resources. You can also use them to scope user permissions by granting a user permission to access or change only resources with certain tag values. In EventBridge, rules and event buses can be tagged. Tags don't have any semantic meaning to Amazon Web Services and are interpreted strictly as strings of characters. You can use the TagResource action with a resource that already has tags. If you specify a new tag key, this tag is appended to the list of tags associated with the resource. If you specify a tag key that is already associated with the resource, the new tag value that you specify replaces the previous value for that tag. You can associate as many as 50 tags with a resource.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.AwsEventsTagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonEventbridge/Requests/Operations/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonEventbridge/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestEventPattern(TestEventPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tests whether the specified event pattern matches the provided event. Most services in Amazon Web Services treat : or / as the same character in Amazon Resource Names (ARNs). However, EventBridge uses an exact match in event patterns and rules. Be sure to use the correct ARN characters when creating event patterns so that they match the ARN syntax in the event you want to match.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TestEventPattern(new TestEventPatternOperationRequest
    {
        XAmzTarget = XAmzTargetTestEventPattern.AwsEventsTestEventPattern,
    });
}
catch (ApiException<TestEventPatternError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestEventPatternOperationRequest](src/AmazonEventbridge/Requests/Operations/TestEventPatternOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[TestEventPatternError](src/AmazonEventbridge/Errors/TestEventPatternError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes one or more tags from the specified EventBridge resource. In Amazon EventBridge, rules and event buses can be tagged.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.AwsEventsUntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonEventbridge/Requests/Operations/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonEventbridge/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## PartnerEventSourceApi

> Source: [PartnerEventSourceApi](src/AmazonEventbridge/Api/PartnerEventSourceApi.cs)

<details>
<summary><code>Task CreatePartnerEventSource(CreatePartnerEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Called by an SaaS partner to create a partner event source. This operation is not used by Amazon Web Services customers. Each partner event source can be used by one Amazon Web Services account to create a matching partner event bus in that Amazon Web Services account. A SaaS partner must create one partner event source for each Amazon Web Services account that wants to receive those event types. A partner event source creates events based on resources within the SaaS partner's service or application. An Amazon Web Services account that creates a partner event bus that matches the partner event source can use that event bus to receive events from the partner, and then process them using Amazon Web Services Events rules and targets. Partner event source names follow this format: partner_name/event_namespace/event_name partner_name is determined during partner registration, and identifies the partner to Amazon Web Services customers. event_namespace is determined by the partner, and is a way for the partner to categorize their events. event_name is determined by the partner, and should uniquely identify an event-generating resource within the partner system. The event_name must be un

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PartnerEventSourceApi.CreatePartnerEventSource(new CreatePartnerEventSourceOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgePartnerEventSourceApi.AwsEventsCreatePartnerEventSource,
    });
}
catch (ApiException<CreatePartnerEventSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreatePartnerEventSourceOperationRequest](src/AmazonEventbridge/Requests/PartnerEventSourceApi/CreatePartnerEventSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CreatePartnerEventSourceError](src/AmazonEventbridge/Errors/CreatePartnerEventSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeletePartnerEventSource(DeletePartnerEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This operation is used by SaaS partners to delete a partner event source. This operation is not used by Amazon Web Services customers. When you delete an event source, the status of the corresponding partner event bus in the Amazon Web Services customer account becomes DELETED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PartnerEventSourceApi.DeletePartnerEventSource(new DeletePartnerEventSourceOperationRequest
    {
        XAmzTarget = XAmzTargetDeletePartnerEventSource.AwsEventsDeletePartnerEventSource,
    });
}
catch (ApiException<DeletePartnerEventSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeletePartnerEventSourceOperationRequest](src/AmazonEventbridge/Requests/PartnerEventSourceApi/DeletePartnerEventSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeletePartnerEventSourceError](src/AmazonEventbridge/Errors/DeletePartnerEventSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribePartnerEventSource(DescribePartnerEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

An SaaS partner can use this operation to list details about a partner event source that they have created. Amazon Web Services customers do not use this operation. Instead, Amazon Web Services customers can use DescribeEventSource to see details about a partner event source that is shared with them.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PartnerEventSourceApi.DescribePartnerEventSource(new DescribePartnerEventSourceOperationRequest
    {
        XAmzTarget = XAmzTargetDescribePartnerEventSource.AwsEventsDescribePartnerEventSource,
    });
}
catch (ApiException<DescribePartnerEventSourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribePartnerEventSourceOperationRequest](src/AmazonEventbridge/Requests/PartnerEventSourceApi/DescribePartnerEventSourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribePartnerEventSourceError](src/AmazonEventbridge/Errors/DescribePartnerEventSourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListPartnerEventSources(ListPartnerEventSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

An SaaS partner can use this operation to list all the partner event source names that they have created. This operation is not used by Amazon Web Services customers.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.PartnerEventSourceApi.ListPartnerEventSources(new ListPartnerEventSourcesOperationRequest
    {
        XAmzTarget = XAmzTargetListPartnerEventSources.AwsEventsListPartnerEventSources,
    });
}
catch (ApiException<ListPartnerEventSourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListPartnerEventSourcesOperationRequest](src/AmazonEventbridge/Requests/PartnerEventSourceApi/ListPartnerEventSourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListPartnerEventSourcesError](src/AmazonEventbridge/Errors/ListPartnerEventSourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ReplayApi

> Source: [ReplayApi](src/AmazonEventbridge/Api/ReplayApi.cs)

<details>
<summary><code>Task CancelReplay(CancelReplayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels the specified replay.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplayApi.CancelReplay(new CancelReplayOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeReplayApi.AwsEventsCancelReplay,
    });
}
catch (ApiException<CancelReplayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelReplayOperationRequest](src/AmazonEventbridge/Requests/ReplayApi/CancelReplayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[CancelReplayError](src/AmazonEventbridge/Errors/CancelReplayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplay(DescribeReplayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves details about a replay. Use DescribeReplay to determine the progress of a running replay. A replay processes events to replay based on the time in the event, and replays them using 1 minute intervals. If you use StartReplay and specify an EventStartTime and an EventEndTime that covers a 20 minute time range, the events are replayed from the first minute of that 20 minute range first. Then the events from the second minute are replayed. You can use DescribeReplay to determine the progress of a replay. The value returned for EventLastReplayedTime indicates the time within the specified time range associated with the last event replayed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplayApi.DescribeReplay(new DescribeReplayOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeReplay.AwsEventsDescribeReplay,
    });
}
catch (ApiException<DescribeReplayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplayOperationRequest](src/AmazonEventbridge/Requests/ReplayApi/DescribeReplayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeReplayError](src/AmazonEventbridge/Errors/DescribeReplayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListReplays(ListReplaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your replays. You can either list all the replays or you can provide a prefix to match to the replay names. Filter parameters are exclusive.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplayApi.ListReplays(new ListReplaysOperationRequest
    {
        XAmzTarget = XAmzTargetListReplays.AwsEventsListReplays,
    });
}
catch (ApiException<ListReplaysError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListReplaysOperationRequest](src/AmazonEventbridge/Requests/ReplayApi/ListReplaysOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListReplaysError](src/AmazonEventbridge/Errors/ListReplaysError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StartReplay(StartReplayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the specified replay. Events are not necessarily replayed in the exact same order that they were added to the archive. A replay processes events to replay based on the time in the event, and replays them using 1 minute intervals. If you specify an EventStartTime and an EventEndTime that covers a 20 minute time range, the events are replayed from the first minute of that 20 minute range first. Then the events from the second minute are replayed. You can use DescribeReplay to determine the progress of a replay. The value returned for EventLastReplayedTime indicates the time within the specified time range associated with the last event replayed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ReplayApi.StartReplay(new StartReplayOperationRequest
    {
        XAmzTarget = XAmzTargetStartReplay.AwsEventsStartReplay,
    });
}
catch (ApiException<StartReplayError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartReplayOperationRequest](src/AmazonEventbridge/Requests/ReplayApi/StartReplayOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[StartReplayError](src/AmazonEventbridge/Errors/StartReplayError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Rules

> Source: [Rules](src/AmazonEventbridge/Api/Rules.cs)

<details>
<summary><code>Task DeleteRule(DeleteRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified rule. Before you can delete the rule, you must remove all targets, using RemoveTargets. When you delete a rule, incoming events might continue to match to the deleted rule. Allow a short period of time for changes to take effect. If you call delete rule multiple times for the same rule, all calls will succeed. When you call delete rule for a non-existent custom eventbus, ResourceNotFoundException is returned. Managed rules are rules created and managed by another Amazon Web Services service on your behalf. These rules are created by those other Amazon Web Services services to support functionality in those services. You can delete these rules using the Force option, but you should do so only if you are sure the other service is not still using that rule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.DeleteRule(new DeleteRuleOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeRulesApi.AwsEventsDeleteRule,
    });
}
catch (ApiException<DeleteRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteRuleOperationRequest](src/AmazonEventbridge/Requests/Rules/DeleteRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DeleteRuleError](src/AmazonEventbridge/Errors/DeleteRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeRule(DescribeRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the specified rule. DescribeRule does not list the targets of a rule. To see the targets associated with a rule, use ListTargetsByRule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.DescribeRule(new DescribeRuleOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeRule.AwsEventsDescribeRule,
    });
}
catch (ApiException<DescribeRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeRuleOperationRequest](src/AmazonEventbridge/Requests/Rules/DescribeRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DescribeRuleError](src/AmazonEventbridge/Errors/DescribeRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisableRule(DisableRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Disables the specified rule. A disabled rule won't match any events, and won't self-trigger if it has a schedule expression. When you disable a rule, incoming events might continue to match to the disabled rule. Allow a short period of time for changes to take effect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.DisableRule(new DisableRuleOperationRequest
    {
        XAmzTarget = XAmzTargetDisableRule.AwsEventsDisableRule,
    });
}
catch (ApiException<DisableRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisableRuleOperationRequest](src/AmazonEventbridge/Requests/Rules/DisableRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[DisableRuleError](src/AmazonEventbridge/Errors/DisableRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task EnableRule(EnableRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables the specified rule. If the rule does not exist, the operation fails. When you enable a rule, incoming events might not immediately start matching to a newly enabled rule. Allow a short period of time for changes to take effect.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.EnableRule(new EnableRuleOperationRequest
    {
        XAmzTarget = XAmzTargetEnableRule.AwsEventsEnableRule,
    });
}
catch (ApiException<EnableRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnableRuleOperationRequest](src/AmazonEventbridge/Requests/Rules/EnableRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[EnableRuleError](src/AmazonEventbridge/Errors/EnableRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListRules(ListRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists your Amazon EventBridge rules. You can either list all the rules or you can provide a prefix to match to the rule names. The maximum number of results per page for requests is 100. ListRules does not list the targets of a rule. To see the targets associated with a rule, use ListTargetsByRule.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.ListRules(new ListRulesOperationRequest { XAmzTarget = XAmzTargetListRules.AwsEventsListRules });
}
catch (ApiException<ListRulesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListRulesOperationRequest](src/AmazonEventbridge/Requests/Rules/ListRulesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListRulesError](src/AmazonEventbridge/Errors/ListRulesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutRule(PutRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates or updates the specified rule. Rules are enabled by default, or based on value of the state. You can disable a rule using DisableRule. A single rule watches for events from a single event bus. Events generated by Amazon Web Services services go to your account's default event bus. Events generated by SaaS partner services or applications go to the matching partner event bus. If you have custom applications or services, you can specify whether their events go to your default event bus or a custom event bus that you have created. For more information, see CreateEventBus. If you are updating an existing rule, the rule is replaced with what you specify in this PutRule command. If you omit arguments in PutRule, the old values for those arguments are not kept. Instead, they are replaced with null values. When you create or update a rule, incoming events might not immediately start matching to new or updated rules. Allow a short period of time for changes to take effect. A rule must contain at least an EventPattern or ScheduleExpression. Rules with EventPatterns are triggered when a matching event is observed. Rules with ScheduleExpressions self-trigger based on the given schedule

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Rules.PutRule(new PutRuleOperationRequest { XAmzTarget = XAmzTargetPutRule.AwsEventsPutRule });
}
catch (ApiException<PutRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutRuleOperationRequest](src/AmazonEventbridge/Requests/Rules/PutRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[PutRuleError](src/AmazonEventbridge/Errors/PutRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Targets

> Source: [Targets](src/AmazonEventbridge/Api/Targets.cs)

<details>
<summary><code>Task ListTargetsByRule(ListTargetsByRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the targets assigned to the specified rule. The maximum number of results per page for requests is 100.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Targets.ListTargetsByRule(new ListTargetsByRuleOperationRequest
    {
        XAmzTarget = XAmzTargetAmazonEventBridgeTargetsApi.AwsEventsListTargetsByRule,
    });
}
catch (ApiException<ListTargetsByRuleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTargetsByRuleOperationRequest](src/AmazonEventbridge/Requests/Targets/ListTargetsByRuleOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[ListTargetsByRuleError](src/AmazonEventbridge/Errors/ListTargetsByRuleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PutTargets(PutTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Adds the specified targets to the specified rule, or updates the targets if they are already associated with the rule. Targets are the resources that are invoked when a rule is triggered. The maximum number of entries per request is 10. Each rule can have up to five (5) targets associated with it at one time. For a list of services you can configure as targets for events, see EventBridge targets in the Amazon EventBridge User Guide . Creating rules with built-in targets is supported only in the Amazon Web Services Management Console. The built-in targets are: Amazon EBS CreateSnapshot API call Amazon EC2 RebootInstances API call Amazon EC2 StopInstances API call Amazon EC2 TerminateInstances API call For some target types, PutTargets provides target-specific parameters. If the target is a Kinesis data stream, you can optionally specify which shard the event goes to by using the KinesisParameters argument. To invoke a command on multiple EC2 instances with one rule, you can use the RunCommandParameters field. To be able to make API calls against the resources that you own, Amazon EventBridge needs the appropriate permissions: For Lambda and Amazon SNS resources, EventBridge relies o

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Targets.PutTargets(new PutTargetsOperationRequest
    {
        XAmzTarget = XAmzTargetPutTargets.AwsEventsPutTargets,
    });
}
catch (ApiException<PutTargetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PutTargetsOperationRequest](src/AmazonEventbridge/Requests/Targets/PutTargetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[PutTargetsError](src/AmazonEventbridge/Errors/PutTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTargets(RemoveTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the specified targets from the specified rule. When the rule is triggered, those targets are no longer be invoked. A successful execution of RemoveTargets doesn't guarantee all targets are removed from the rule, it means that the target(s) listed in the request are removed. When you remove a target, when the associated rule triggers, removed targets might continue to be invoked. Allow a short period of time for changes to take effect. This action can partially fail if too many requests are made at the same time. If that happens, FailedEntryCount is non-zero in the response and each entry in FailedEntries provides the ID of the failed target and the error code. The maximum number of entries per request is 10.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Targets.RemoveTargets(new RemoveTargetsOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveTargets.AwsEventsRemoveTargets,
    });
}
catch (ApiException<RemoveTargetsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTargetsOperationRequest](src/AmazonEventbridge/Requests/Targets/RemoveTargetsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonEventbridge/Core/Exceptions/ApiException.cs)&lt;[RemoveTargetsError](src/AmazonEventbridge/Errors/RemoveTargetsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

