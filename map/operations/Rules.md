<!-- Generated file — do not edit; regenerated with the SDK. -->

# Rules — operations

Accessor: `client.Rules` · Source: `src/AmazonEventbridge/Api/Rules.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteRule

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteRule(DeleteRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteRuleOperationRequest` | `src/AmazonEventbridge/Requests/Rules/DeleteRuleOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeRulesApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeRulesApi.cs` |
| `DeleteRuleError` | `src/AmazonEventbridge/Errors/DeleteRuleError.cs` |

### DescribeRule

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeRule(DescribeRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeRuleOperationRequest` | `src/AmazonEventbridge/Requests/Rules/DescribeRuleOperationRequest.cs` |
| `XAmzTargetDescribeRule` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeRule.cs` |
| `DescribeRuleError` | `src/AmazonEventbridge/Errors/DescribeRuleError.cs` |

### DisableRule

- **Auth**: `options.Sigv4`
- **Signature**: `DisableRule(DisableRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DisableRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisableRuleOperationRequest` | `src/AmazonEventbridge/Requests/Rules/DisableRuleOperationRequest.cs` |
| `XAmzTargetDisableRule` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDisableRule.cs` |
| `DisableRuleError` | `src/AmazonEventbridge/Errors/DisableRuleError.cs` |

### EnableRule

- **Auth**: `options.Sigv4`
- **Signature**: `EnableRule(EnableRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<EnableRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EnableRuleOperationRequest` | `src/AmazonEventbridge/Requests/Rules/EnableRuleOperationRequest.cs` |
| `XAmzTargetEnableRule` | `src/AmazonEventbridge/Models/Enums/XAmzTargetEnableRule.cs` |
| `EnableRuleError` | `src/AmazonEventbridge/Errors/EnableRuleError.cs` |

### ListRules

- **Auth**: `options.Sigv4`
- **Signature**: `ListRules(ListRulesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListRulesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListRulesOperationRequest` | `src/AmazonEventbridge/Requests/Rules/ListRulesOperationRequest.cs` |
| `XAmzTargetListRules` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListRules.cs` |
| `ListRulesError` | `src/AmazonEventbridge/Errors/ListRulesError.cs` |

### PutRule

- **Auth**: `options.Sigv4`
- **Signature**: `PutRule(PutRuleOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PutRuleError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRuleOperationRequest` | `src/AmazonEventbridge/Requests/Rules/PutRuleOperationRequest.cs` |
| `XAmzTargetPutRule` | `src/AmazonEventbridge/Models/Enums/XAmzTargetPutRule.cs` |
| `PutRuleError` | `src/AmazonEventbridge/Errors/PutRuleError.cs` |

