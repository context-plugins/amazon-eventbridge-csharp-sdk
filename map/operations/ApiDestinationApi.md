<!-- Generated file — do not edit; regenerated with the SDK. -->

# ApiDestinationApi — operations

Accessor: `client.ApiDestinationApi` · Source: `src/AmazonEventbridge/Api/ApiDestinationApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateApiDestination

- **Auth**: `options.Sigv4`
- **Signature**: `CreateApiDestination(CreateApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateApiDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateApiDestinationOperationRequest` | `src/AmazonEventbridge/Requests/ApiDestinationApi/CreateApiDestinationOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonEventbridge/Models/Enums/XAmzTarget.cs` |
| `CreateApiDestinationError` | `src/AmazonEventbridge/Errors/CreateApiDestinationError.cs` |

### DeleteApiDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteApiDestination(DeleteApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteApiDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteApiDestinationOperationRequest` | `src/AmazonEventbridge/Requests/ApiDestinationApi/DeleteApiDestinationOperationRequest.cs` |
| `XAmzTargetDeleteApiDestination` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeleteApiDestination.cs` |
| `DeleteApiDestinationError` | `src/AmazonEventbridge/Errors/DeleteApiDestinationError.cs` |

### DescribeApiDestination

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeApiDestination(DescribeApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeApiDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeApiDestinationOperationRequest` | `src/AmazonEventbridge/Requests/ApiDestinationApi/DescribeApiDestinationOperationRequest.cs` |
| `XAmzTargetDescribeApiDestination` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeApiDestination.cs` |
| `DescribeApiDestinationError` | `src/AmazonEventbridge/Errors/DescribeApiDestinationError.cs` |

### ListApiDestinations

- **Auth**: `options.Sigv4`
- **Signature**: `ListApiDestinations(ListApiDestinationsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListApiDestinationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListApiDestinationsOperationRequest` | `src/AmazonEventbridge/Requests/ApiDestinationApi/ListApiDestinationsOperationRequest.cs` |
| `XAmzTargetListApiDestinations` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListApiDestinations.cs` |
| `ListApiDestinationsError` | `src/AmazonEventbridge/Errors/ListApiDestinationsError.cs` |

### UpdateApiDestination

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateApiDestination(UpdateApiDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateApiDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateApiDestinationOperationRequest` | `src/AmazonEventbridge/Requests/ApiDestinationApi/UpdateApiDestinationOperationRequest.cs` |
| `XAmzTargetUpdateApiDestination` | `src/AmazonEventbridge/Models/Enums/XAmzTargetUpdateApiDestination.cs` |
| `UpdateApiDestinationError` | `src/AmazonEventbridge/Errors/UpdateApiDestinationError.cs` |

