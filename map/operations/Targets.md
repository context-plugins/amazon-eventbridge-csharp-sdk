<!-- Generated file — do not edit; regenerated with the SDK. -->

# Targets — operations

Accessor: `client.Targets` · Source: `src/AmazonEventbridge/Api/Targets.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ListTargetsByRule

- **Auth**: `options.Sigv4`
- **Signature**: `ListTargetsByRule(ListTargetsByRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTargetsByRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTargetsByRuleOperationRequest` | `src/AmazonEventbridge/Requests/Targets/ListTargetsByRuleOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeTargetsApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeTargetsApi.cs` |
| `ListTargetsByRuleError` | `src/AmazonEventbridge/Errors/ListTargetsByRuleError.cs` |

### PutTargets

- **Auth**: `options.Sigv4`
- **Signature**: `PutTargets(PutTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutTargetsOperationRequest` | `src/AmazonEventbridge/Requests/Targets/PutTargetsOperationRequest.cs` |
| `XAmzTargetPutTargets` | `src/AmazonEventbridge/Models/Enums/XAmzTargetPutTargets.cs` |
| `PutTargetsError` | `src/AmazonEventbridge/Errors/PutTargetsError.cs` |

### RemoveTargets

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTargets(RemoveTargetsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveTargetsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTargetsOperationRequest` | `src/AmazonEventbridge/Requests/Targets/RemoveTargetsOperationRequest.cs` |
| `XAmzTargetRemoveTargets` | `src/AmazonEventbridge/Models/Enums/XAmzTargetRemoveTargets.cs` |
| `RemoveTargetsError` | `src/AmazonEventbridge/Errors/RemoveTargetsError.cs` |

