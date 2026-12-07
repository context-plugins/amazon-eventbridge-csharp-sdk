<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonEventbridge/Api/Operations.cs` · 14 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### ActivateEventSource

- **Auth**: `options.Sigv4`
- **Signature**: `ActivateEventSource(ActivateEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ActivateEventSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ActivateEventSourceOperationRequest` | `src/AmazonEventbridge/Requests/Operations/ActivateEventSourceOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeOperationsApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeOperationsApi.cs` |
| `ActivateEventSourceError` | `src/AmazonEventbridge/Errors/ActivateEventSourceError.cs` |

### DeactivateEventSource

- **Auth**: `options.Sigv4`
- **Signature**: `DeactivateEventSource(DeactivateEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeactivateEventSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeactivateEventSourceOperationRequest` | `src/AmazonEventbridge/Requests/Operations/DeactivateEventSourceOperationRequest.cs` |
| `XAmzTargetDeactivateEventSource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeactivateEventSource.cs` |
| `DeactivateEventSourceError` | `src/AmazonEventbridge/Errors/DeactivateEventSourceError.cs` |

### DeauthorizeConnection

- **Auth**: `options.Sigv4`
- **Signature**: `DeauthorizeConnection(DeauthorizeConnectionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeauthorizeConnectionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeauthorizeConnectionOperationRequest` | `src/AmazonEventbridge/Requests/Operations/DeauthorizeConnectionOperationRequest.cs` |
| `XAmzTargetDeauthorizeConnection` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeauthorizeConnection.cs` |
| `DeauthorizeConnectionError` | `src/AmazonEventbridge/Errors/DeauthorizeConnectionError.cs` |

### DescribeEventSource

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEventSource(DescribeEventSourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEventSourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventSourceOperationRequest` | `src/AmazonEventbridge/Requests/Operations/DescribeEventSourceOperationRequest.cs` |
| `XAmzTargetDescribeEventSource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeEventSource.cs` |
| `DescribeEventSourceError` | `src/AmazonEventbridge/Errors/DescribeEventSourceError.cs` |

### ListEventSources

- **Auth**: `options.Sigv4`
- **Signature**: `ListEventSources(ListEventSourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEventSourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEventSourcesOperationRequest` | `src/AmazonEventbridge/Requests/Operations/ListEventSourcesOperationRequest.cs` |
| `XAmzTargetListEventSources` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListEventSources.cs` |
| `ListEventSourcesError` | `src/AmazonEventbridge/Errors/ListEventSourcesError.cs` |

### ListPartnerEventSourceAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListPartnerEventSourceAccounts(ListPartnerEventSourceAccountsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListPartnerEventSourceAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListPartnerEventSourceAccountsOperationRequest` | `src/AmazonEventbridge/Requests/Operations/ListPartnerEventSourceAccountsOperationRequest.cs` |
| `XAmzTargetListPartnerEventSourceAccounts` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListPartnerEventSourceAccounts.cs` |
| `ListPartnerEventSourceAccountsError` | `src/AmazonEventbridge/Errors/ListPartnerEventSourceAccountsError.cs` |

### ListRuleNamesByTarget

- **Auth**: `options.Sigv4`
- **Signature**: `ListRuleNamesByTarget(ListRuleNamesByTargetOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRuleNamesByTargetError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRuleNamesByTargetOperationRequest` | `src/AmazonEventbridge/Requests/Operations/ListRuleNamesByTargetOperationRequest.cs` |
| `XAmzTargetListRuleNamesByTarget` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListRuleNamesByTarget.cs` |
| `ListRuleNamesByTargetError` | `src/AmazonEventbridge/Errors/ListRuleNamesByTargetError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonEventbridge/Requests/Operations/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonEventbridge/Errors/ListTagsForResourceError.cs` |

### PutPartnerEvents

- **Auth**: `options.Sigv4`
- **Signature**: `PutPartnerEvents(PutPartnerEventsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutPartnerEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPartnerEventsOperationRequest` | `src/AmazonEventbridge/Requests/Operations/PutPartnerEventsOperationRequest.cs` |
| `XAmzTargetPutPartnerEvents` | `src/AmazonEventbridge/Models/Enums/XAmzTargetPutPartnerEvents.cs` |
| `PutPartnerEventsError` | `src/AmazonEventbridge/Errors/PutPartnerEventsError.cs` |

### PutPermission

- **Auth**: `options.Sigv4`
- **Signature**: `PutPermission(PutPermissionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutPermissionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutPermissionOperationRequest` | `src/AmazonEventbridge/Requests/Operations/PutPermissionOperationRequest.cs` |
| `XAmzTargetPutPermission` | `src/AmazonEventbridge/Models/Enums/XAmzTargetPutPermission.cs` |
| `PutPermissionError` | `src/AmazonEventbridge/Errors/PutPermissionError.cs` |

### RemovePermission

- **Auth**: `options.Sigv4`
- **Signature**: `RemovePermission(RemovePermissionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemovePermissionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemovePermissionOperationRequest` | `src/AmazonEventbridge/Requests/Operations/RemovePermissionOperationRequest.cs` |
| `XAmzTargetRemovePermission` | `src/AmazonEventbridge/Models/Enums/XAmzTargetRemovePermission.cs` |
| `RemovePermissionError` | `src/AmazonEventbridge/Errors/RemovePermissionError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonEventbridge/Requests/Operations/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonEventbridge/Errors/TagResourceError.cs` |

### TestEventPattern

- **Auth**: `options.Sigv4`
- **Signature**: `TestEventPattern(TestEventPatternOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TestEventPatternError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestEventPatternOperationRequest` | `src/AmazonEventbridge/Requests/Operations/TestEventPatternOperationRequest.cs` |
| `XAmzTargetTestEventPattern` | `src/AmazonEventbridge/Models/Enums/XAmzTargetTestEventPattern.cs` |
| `TestEventPatternError` | `src/AmazonEventbridge/Errors/TestEventPatternError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonEventbridge/Requests/Operations/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonEventbridge/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonEventbridge/Errors/UntagResourceError.cs` |

