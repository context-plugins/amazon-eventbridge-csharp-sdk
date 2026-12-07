<!-- Generated file — do not edit; regenerated with the SDK. -->

# EventBuses — operations

Accessor: `client.EventBuses` · Source: `src/AmazonEventbridge/Api/EventBuses.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEventBus2

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEventBus2(CreateEventBus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEventBus2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEventBus2Request` | `src/AmazonEventbridge/Requests/EventBuses/CreateEventBus2Request.cs` |
| `XAmzTargetCreateEventBus` | `src/AmazonEventbridge/Models/Enums/XAmzTargetCreateEventBus.cs` |
| `CreateEventBus2Error` | `src/AmazonEventbridge/Errors/CreateEventBus2Error.cs` |

### DeleteEventBus2

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEventBus2(DeleteEventBus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEventBus2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEventBus2Request` | `src/AmazonEventbridge/Requests/EventBuses/DeleteEventBus2Request.cs` |
| `XAmzTargetDeleteEventBus` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeleteEventBus.cs` |
| `DeleteEventBus2Error` | `src/AmazonEventbridge/Errors/DeleteEventBus2Error.cs` |

### DescribeEventBus2

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventBus2(DescribeEventBus2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEventBus2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventBus2Request` | `src/AmazonEventbridge/Requests/EventBuses/DescribeEventBus2Request.cs` |
| `XAmzTargetDescribeEventBus` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeEventBus.cs` |
| `DescribeEventBus2Error` | `src/AmazonEventbridge/Errors/DescribeEventBus2Error.cs` |

### ListEventBuses

- **Auth**: `options.Sigv4`
- **Signature**: `ListEventBuses(ListEventBusesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEventBusesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventBusesOperationRequest` | `src/AmazonEventbridge/Requests/EventBuses/ListEventBusesOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeEventBusesApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeEventBusesApi.cs` |
| `ListEventBusesError` | `src/AmazonEventbridge/Errors/ListEventBusesError.cs` |

