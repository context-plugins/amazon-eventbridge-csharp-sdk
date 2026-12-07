<!-- Generated file — do not edit; regenerated with the SDK. -->

# ConnectionApi — operations

Accessor: `client.ConnectionApi` · Source: `src/AmazonEventbridge/Api/ConnectionApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnection

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnection(CreateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectionOperationRequest` | `src/AmazonEventbridge/Requests/ConnectionApi/CreateConnectionOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeConnectionApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeConnectionApi.cs` |
| `CreateConnectionError` | `src/AmazonEventbridge/Errors/CreateConnectionError.cs` |

### DeleteConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnection(DeleteConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectionOperationRequest` | `src/AmazonEventbridge/Requests/ConnectionApi/DeleteConnectionOperationRequest.cs` |
| `XAmzTargetDeleteConnection` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeleteConnection.cs` |
| `DeleteConnectionError` | `src/AmazonEventbridge/Errors/DeleteConnectionError.cs` |

### DescribeConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnection(DescribeConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectionOperationRequest` | `src/AmazonEventbridge/Requests/ConnectionApi/DescribeConnectionOperationRequest.cs` |
| `XAmzTargetDescribeConnection` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeConnection.cs` |
| `DescribeConnectionError` | `src/AmazonEventbridge/Errors/DescribeConnectionError.cs` |

### ListConnections

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnections(ListConnectionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListConnectionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectionsOperationRequest` | `src/AmazonEventbridge/Requests/ConnectionApi/ListConnectionsOperationRequest.cs` |
| `XAmzTargetListConnections` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListConnections.cs` |
| `ListConnectionsError` | `src/AmazonEventbridge/Errors/ListConnectionsError.cs` |

### UpdateConnection

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnection(UpdateConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectionOperationRequest` | `src/AmazonEventbridge/Requests/ConnectionApi/UpdateConnectionOperationRequest.cs` |
| `XAmzTargetUpdateConnection` | `src/AmazonEventbridge/Models/Enums/XAmzTargetUpdateConnection.cs` |
| `UpdateConnectionError` | `src/AmazonEventbridge/Errors/UpdateConnectionError.cs` |

