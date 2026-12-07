<!-- Generated file — do not edit; regenerated with the SDK. -->

# EndpointApi — operations

Accessor: `client.EndpointApi` · Source: `src/AmazonEventbridge/Api/EndpointApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEndpoint(CreateEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEndpointOperationRequest` | `src/AmazonEventbridge/Requests/EndpointApi/CreateEndpointOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeEndpointApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeEndpointApi.cs` |
| `CreateEndpointError` | `src/AmazonEventbridge/Errors/CreateEndpointError.cs` |

### DeleteEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEndpoint(DeleteEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEndpointOperationRequest` | `src/AmazonEventbridge/Requests/EndpointApi/DeleteEndpointOperationRequest.cs` |
| `XAmzTargetDeleteEndpoint` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeleteEndpoint.cs` |
| `DeleteEndpointError` | `src/AmazonEventbridge/Errors/DeleteEndpointError.cs` |

### DescribeEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpoint(DescribeEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpointOperationRequest` | `src/AmazonEventbridge/Requests/EndpointApi/DescribeEndpointOperationRequest.cs` |
| `XAmzTargetDescribeEndpoint` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeEndpoint.cs` |
| `DescribeEndpointError` | `src/AmazonEventbridge/Errors/DescribeEndpointError.cs` |

### ListEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `ListEndpoints(ListEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEndpointsOperationRequest` | `src/AmazonEventbridge/Requests/EndpointApi/ListEndpointsOperationRequest.cs` |
| `XAmzTargetListEndpoints` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListEndpoints.cs` |
| `ListEndpointsError` | `src/AmazonEventbridge/Errors/ListEndpointsError.cs` |

### UpdateEndpoint

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEndpoint(UpdateEndpointOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEndpointError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEndpointOperationRequest` | `src/AmazonEventbridge/Requests/EndpointApi/UpdateEndpointOperationRequest.cs` |
| `XAmzTargetUpdateEndpoint` | `src/AmazonEventbridge/Models/Enums/XAmzTargetUpdateEndpoint.cs` |
| `UpdateEndpointError` | `src/AmazonEventbridge/Errors/UpdateEndpointError.cs` |

