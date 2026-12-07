<!-- Generated file — do not edit; regenerated with the SDK. -->

# Events — operations

Accessor: `client.Events` · Source: `src/AmazonEventbridge/Api/Events.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutEvents

- **Auth**: `options.Sigv4`
- **Signature**: `PutEvents(PutEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutEventsOperationRequest` | `src/AmazonEventbridge/Requests/Events/PutEventsOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeEventsApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeEventsApi.cs` |
| `PutEventsError` | `src/AmazonEventbridge/Errors/PutEventsError.cs` |

