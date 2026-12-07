<!-- Generated file — do not edit; regenerated with the SDK. -->

# Archives — operations

Accessor: `client.Archives` · Source: `src/AmazonEventbridge/Api/Archives.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateArchive

- **Auth**: `options.Sigv4`
- **Signature**: `CreateArchive(CreateArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateArchiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateArchiveOperationRequest` | `src/AmazonEventbridge/Requests/Archives/CreateArchiveOperationRequest.cs` |
| `XAmzTargetAmazonEventBridgeArchivesApi` | `src/AmazonEventbridge/Models/Enums/XAmzTargetAmazonEventBridgeArchivesApi.cs` |
| `CreateArchiveError` | `src/AmazonEventbridge/Errors/CreateArchiveError.cs` |

### DeleteArchive

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteArchive(DeleteArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteArchiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteArchiveOperationRequest` | `src/AmazonEventbridge/Requests/Archives/DeleteArchiveOperationRequest.cs` |
| `XAmzTargetDeleteArchive` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDeleteArchive.cs` |
| `DeleteArchiveError` | `src/AmazonEventbridge/Errors/DeleteArchiveError.cs` |

### DescribeArchive

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeArchive(DescribeArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeArchiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeArchiveOperationRequest` | `src/AmazonEventbridge/Requests/Archives/DescribeArchiveOperationRequest.cs` |
| `XAmzTargetDescribeArchive` | `src/AmazonEventbridge/Models/Enums/XAmzTargetDescribeArchive.cs` |
| `DescribeArchiveError` | `src/AmazonEventbridge/Errors/DescribeArchiveError.cs` |

### ListArchives

- **Auth**: `options.Sigv4`
- **Signature**: `ListArchives(ListArchivesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListArchivesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListArchivesOperationRequest` | `src/AmazonEventbridge/Requests/Archives/ListArchivesOperationRequest.cs` |
| `XAmzTargetListArchives` | `src/AmazonEventbridge/Models/Enums/XAmzTargetListArchives.cs` |
| `ListArchivesError` | `src/AmazonEventbridge/Errors/ListArchivesError.cs` |

### UpdateArchive

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateArchive(UpdateArchiveOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateArchiveError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateArchiveOperationRequest` | `src/AmazonEventbridge/Requests/Archives/UpdateArchiveOperationRequest.cs` |
| `XAmzTargetUpdateArchive` | `src/AmazonEventbridge/Models/Enums/XAmzTargetUpdateArchive.cs` |
| `UpdateArchiveError` | `src/AmazonEventbridge/Errors/UpdateArchiveError.cs` |

