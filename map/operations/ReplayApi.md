<!-- Generated file — do not edit; regenerated with the SDK. -->

# ReplayApi — operations

Accessor: `client.ReplayApi` · Source: `src/AmazonEventbridge/Api/ReplayApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelReplay

- **Auth**: `options.Sigv4`
- **Signature**: `CancelReplay(CancelReplayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CancelReplayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelReplayOperationRequest` | `src/AmazonEventbridge/Requests/ReplayApi/CancelReplayOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeReplayApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeReplayApi.cs` |
| `CancelReplayError` | `src/AmazonEventbridge/Errors/CancelReplayError.cs` |

### DescribeReplay

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplay(DescribeReplayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeReplayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplayOperationRequest` | `src/AmazonEventbridge/Requests/ReplayApi/DescribeReplayOperationRequest.cs` |
| `XAmzTargetDescribeReplay` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeReplay.cs` |
| `DescribeReplayError` | `src/AmazonEventbridge/Errors/DescribeReplayError.cs` |

### ListReplays

- **Auth**: `options.Sigv4`
- **Signature**: `ListReplays(ListReplaysOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListReplaysError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListReplaysOperationRequest` | `src/AmazonEventbridge/Requests/ReplayApi/ListReplaysOperationRequest.cs` |
| `XAmzTargetListReplays` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListReplays.cs` |
| `ListReplaysError` | `src/AmazonEventbridge/Errors/ListReplaysError.cs` |

### StartReplay

- **Auth**: `options.Sigv4`
- **Signature**: `StartReplay(StartReplayOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<StartReplayError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartReplayOperationRequest` | `src/AmazonEventbridge/Requests/ReplayApi/StartReplayOperationRequest.cs` |
| `XAmzTargetStartReplay` | `src/AmazonEventbridge/Models/Enums/XAmzTargetStartReplay.cs` |
| `StartReplayError` | `src/AmazonEventbridge/Errors/StartReplayError.cs` |

