<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventBusApi — operations

Accessor: `client.EventBusApi` · Source: `src/AmazonEventbridge/Api/EventBusApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventBus

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventBus(CreateEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEventBusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventBusOperationRequest` | `src/AmazonEventbridge/Requests/EventBusApi/CreateEventBusOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeEventBusApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeEventBusApi.cs` |
| `CreateEventBusError` | `src/AmazonEventbridge/Errors/CreateEventBusError.cs` |

### DeleteEventBus

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventBus(DeleteEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventBusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventBusOperationRequest` | `src/AmazonEventbridge/Requests/EventBusApi/DeleteEventBusOperationRequest.cs` |
| `XAmzTargetDeleteEventBus` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeleteEventBus.cs` |
| `DeleteEventBusError` | `src/AmazonEventbridge/Errors/DeleteEventBusError.cs` |

### DescribeEventBus

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventBus(DescribeEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEventBusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventBusOperationRequest` | `src/AmazonEventbridge/Requests/EventBusApi/DescribeEventBusOperationRequest.cs` |
| `XAmzTargetDescribeEventBus` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeEventBus.cs` |
| `DescribeEventBusError` | `src/AmazonEventbridge/Errors/DescribeEventBusError.cs` |

### UpdateEventBus

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEventBus(UpdateEventBusOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEventBusError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEventBusOperationRequest` | `src/AmazonEventbridge/Requests/EventBusApi/UpdateEventBusOperationRequest.cs` |
| `XAmzTargetUpdateEventBus` | `src/AmazonEventbridge/Models/Enums/XAmzTargetUpdateEventBus.cs` |
| `UpdateEventBusError` | `src/AmazonEventbridge/Errors/UpdateEventBusError.cs` |

