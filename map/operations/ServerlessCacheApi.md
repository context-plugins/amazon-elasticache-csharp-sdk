<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServerlessCacheApi — operations

Accessor: `client.ServerlessCacheApi` · Source: `src/AmazonElasticache/Api/ServerlessCacheApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateServerlessCache

- **Auth**: `options.Sigv4`
- **Signature**: `CreateServerlessCache(CreateServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateServerlessCacheError>> CreateServerlessCacheAsResult(CreateServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateServerlessCacheError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 408] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateServerlessCacheOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheApi/CreateServerlessCacheOperationRequest.cs` |
| `ActionCreateServerlessCacheRequest` | `src/AmazonElasticache/Models/ActionCreateServerlessCacheRequest.cs` |
| `CreateServerlessCacheError` | `src/AmazonElasticache/Errors/CreateServerlessCacheError.cs` |

### DeleteServerlessCache

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteServerlessCache(DeleteServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteServerlessCacheError>> DeleteServerlessCacheAsResult(DeleteServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteServerlessCacheError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 408] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServerlessCacheOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheApi/DeleteServerlessCacheOperationRequest.cs` |
| `ActionDeleteServerlessCacheRequest` | `src/AmazonElasticache/Models/ActionDeleteServerlessCacheRequest.cs` |
| `DeleteServerlessCacheError` | `src/AmazonElasticache/Errors/DeleteServerlessCacheError.cs` |

### DescribeServerlessCaches

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServerlessCaches(DescribeServerlessCachesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServerlessCachesError>> DescribeServerlessCachesAsResult(DescribeServerlessCachesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServerlessCachesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServerlessCachesOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheApi/DescribeServerlessCachesOperationRequest.cs` |
| `ActionDescribeServerlessCachesRequest` | `src/AmazonElasticache/Models/ActionDescribeServerlessCachesRequest.cs` |
| `DescribeServerlessCachesError` | `src/AmazonElasticache/Errors/DescribeServerlessCachesError.cs` |

### ModifyServerlessCache

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyServerlessCache(ModifyServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyServerlessCacheError>> ModifyServerlessCacheAsResult(ModifyServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyServerlessCacheError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 408] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyServerlessCacheOperationRequest` | `src/AmazonElasticache/Requests/ServerlessCacheApi/ModifyServerlessCacheOperationRequest.cs` |
| `ActionModifyServerlessCacheRequest` | `src/AmazonElasticache/Models/ActionModifyServerlessCacheRequest.cs` |
| `ModifyServerlessCacheError` | `src/AmazonElasticache/Errors/ModifyServerlessCacheError.cs` |

