<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServerlessCacheSnapshotApi — operations

Accessor: `client.ServerlessCacheSnapshotApi` · Source: `src/AmazonElasticache/Api/ServerlessCacheSnapshotApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateServerlessCacheSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateServerlessCacheSnapshot(CreateServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateServerlessCacheSnapshotError>> CreateServerlessCacheSnapshotAsResult(CreateServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServerlessCacheSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServerlessCacheSnapshotOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/CreateServerlessCacheSnapshotOperationRequest.cs` |
| `ActionCreateServerlessCacheSnapshotRequest` | `src/AmazonElasticache/Models/ActionCreateServerlessCacheSnapshotRequest.cs` |
| `CreateServerlessCacheSnapshotError` | `src/AmazonElasticache/Errors/CreateServerlessCacheSnapshotError.cs` |

### DeleteServerlessCacheSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServerlessCacheSnapshot(DeleteServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteServerlessCacheSnapshotError>> DeleteServerlessCacheSnapshotAsResult(DeleteServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServerlessCacheSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServerlessCacheSnapshotOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/DeleteServerlessCacheSnapshotOperationRequest.cs` |
| `ActionDeleteServerlessCacheSnapshotRequest` | `src/AmazonElasticache/Models/ActionDeleteServerlessCacheSnapshotRequest.cs` |
| `DeleteServerlessCacheSnapshotError` | `src/AmazonElasticache/Errors/DeleteServerlessCacheSnapshotError.cs` |

### DescribeServerlessCacheSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServerlessCacheSnapshots(DescribeServerlessCacheSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServerlessCacheSnapshotsError>> DescribeServerlessCacheSnapshotsAsResult(DescribeServerlessCacheSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServerlessCacheSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServerlessCacheSnapshotsOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/DescribeServerlessCacheSnapshotsOperationRequest.cs` |
| `ActionDescribeServerlessCacheSnapshotsRequest` | `src/AmazonElasticache/Models/ActionDescribeServerlessCacheSnapshotsRequest.cs` |
| `DescribeServerlessCacheSnapshotsError` | `src/AmazonElasticache/Errors/DescribeServerlessCacheSnapshotsError.cs` |

### ExportServerlessCacheSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `ExportServerlessCacheSnapshot(ExportServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ExportServerlessCacheSnapshotError>> ExportServerlessCacheSnapshotAsResult(ExportServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ExportServerlessCacheSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ExportServerlessCacheSnapshotOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/ExportServerlessCacheSnapshotOperationRequest.cs` |
| `ActionExportServerlessCacheSnapshotRequest` | `src/AmazonElasticache/Models/ActionExportServerlessCacheSnapshotRequest.cs` |
| `ExportServerlessCacheSnapshotError` | `src/AmazonElasticache/Errors/ExportServerlessCacheSnapshotError.cs` |

