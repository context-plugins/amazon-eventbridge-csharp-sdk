<!-- Generated file — do not edit; regenerated with the SDK. -->

# PartnerEventSourceApi — operations

Accessor: `client.PartnerEventSourceApi` · Source: `src/AmazonEventbridge/Api/PartnerEventSourceApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreatePartnerEventSource

- **Auth**: `options.Sigv4`
- **Signature**: `CreatePartnerEventSource(CreatePartnerEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreatePartnerEventSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreatePartnerEventSourceOperationRequest` | `src/AmazonEventbridge/Requests/PartnerEventSourceApi/CreatePartnerEventSourceOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgePartnerEventSourceApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgePartnerEventSourceApi.cs` |
| `CreatePartnerEventSourceError` | `src/AmazonEventbridge/Errors/CreatePartnerEventSourceError.cs` |

### DeletePartnerEventSource

- **Auth**: `options.Sigv4`
- **Signature**: `DeletePartnerEventSource(DeletePartnerEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeletePartnerEventSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeletePartnerEventSourceOperationRequest` | `src/AmazonEventbridge/Requests/PartnerEventSourceApi/DeletePartnerEventSourceOperationRequest.cs` |
| `XAmzTargetDeletePartnerEventSource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeletePartnerEventSource.cs` |
| `DeletePartnerEventSourceError` | `src/AmazonEventbridge/Errors/DeletePartnerEventSourceError.cs` |

### DescribePartnerEventSource

- **Auth**: `options.Sigv4`
- **Signature**: `DescribePartnerEventSource(DescribePartnerEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribePartnerEventSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribePartnerEventSourceOperationRequest` | `src/AmazonEventbridge/Requests/PartnerEventSourceApi/DescribePartnerEventSourceOperationRequest.cs` |
| `XAmzTargetDescribePartnerEventSource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribePartnerEventSource.cs` |
| `DescribePartnerEventSourceError` | `src/AmazonEventbridge/Errors/DescribePartnerEventSourceError.cs` |

### ListPartnerEventSources

- **Auth**: `options.Sigv4`
- **Signature**: `ListPartnerEventSources(ListPartnerEventSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPartnerEventSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPartnerEventSourcesOperationRequest` | `src/AmazonEventbridge/Requests/PartnerEventSourceApi/ListPartnerEventSourcesOperationRequest.cs` |
| `XAmzTargetListPartnerEventSources` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListPartnerEventSources.cs` |
| `ListPartnerEventSourcesError` | `src/AmazonEventbridge/Errors/ListPartnerEventSourcesError.cs` |

