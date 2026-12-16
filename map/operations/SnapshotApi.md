<!-- Generated file — do not edit; regenerated with the SDK. -->

# SnapshotApi — operations

Accessor: `client.SnapshotApi` · Source: `src/AmazonElasticache/Api/SnapshotApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CreateSnapshot(CreateSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateSnapshotError>> CreateSnapshotAsResult(CreateSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateSnapshotRequest` | `src/AmazonElasticache/Requests/SnapshotApi/CreateSnapshotRequest.cs` |
| `ActionCreateSnapshotRequest` | `src/AmazonElasticache/Models/ActionCreateSnapshotRequest.cs` |
| `CreateSnapshotError` | `src/AmazonElasticache/Errors/CreateSnapshotError.cs` |

### DeleteSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSnapshot(DeleteSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteSnapshotError>> DeleteSnapshotAsResult(DeleteSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSnapshotRequest` | `src/AmazonElasticache/Requests/SnapshotApi/DeleteSnapshotRequest.cs` |
| `ActionDeleteSnapshotRequest` | `src/AmazonElasticache/Models/ActionDeleteSnapshotRequest.cs` |
| `DeleteSnapshotError` | `src/AmazonElasticache/Errors/DeleteSnapshotError.cs` |

### DescribeSnapshots

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSnapshots(DescribeSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeSnapshotsError>> DescribeSnapshotsAsResult(DescribeSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeSnapshotsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSnapshotsRequest` | `src/AmazonElasticache/Requests/SnapshotApi/DescribeSnapshotsRequest.cs` |
| `ActionDescribeSnapshotsRequest` | `src/AmazonElasticache/Models/ActionDescribeSnapshotsRequest.cs` |
| `DescribeSnapshotsError` | `src/AmazonElasticache/Errors/DescribeSnapshotsError.cs` |

