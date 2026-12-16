<!-- Generated file — do not edit; regenerated with the SDK. -->

# CacheParameterGroupApi — operations

Accessor: `client.CacheParameterGroupApi` · Source: `src/AmazonElasticache/Api/CacheParameterGroupApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCacheParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCacheParameterGroup(CreateCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCacheParameterGroupError>> CreateCacheParameterGroupAsResult(CreateCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCacheParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCacheParameterGroupRequest` | `src/AmazonElasticache/Requests/CacheParameterGroupApi/CreateCacheParameterGroupRequest.cs` |
| `ActionCreateCacheParameterGroupRequest` | `src/AmazonElasticache/Models/ActionCreateCacheParameterGroupRequest.cs` |
| `CreateCacheParameterGroupError` | `src/AmazonElasticache/Errors/CreateCacheParameterGroupError.cs` |

### DeleteCacheParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCacheParameterGroup(DeleteCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCacheParameterGroupError>> DeleteCacheParameterGroupAsResult(DeleteCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCacheParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCacheParameterGroupRequest` | `src/AmazonElasticache/Requests/CacheParameterGroupApi/DeleteCacheParameterGroupRequest.cs` |
| `ActionDeleteCacheParameterGroupRequest` | `src/AmazonElasticache/Models/ActionDeleteCacheParameterGroupRequest.cs` |
| `DeleteCacheParameterGroupError` | `src/AmazonElasticache/Errors/DeleteCacheParameterGroupError.cs` |

### DescribeCacheParameterGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCacheParameterGroups(DescribeCacheParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCacheParameterGroupsError>> DescribeCacheParameterGroupsAsResult(DescribeCacheParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCacheParameterGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCacheParameterGroupsRequest` | `src/AmazonElasticache/Requests/CacheParameterGroupApi/DescribeCacheParameterGroupsRequest.cs` |
| `ActionDescribeCacheParameterGroupsRequest` | `src/AmazonElasticache/Models/ActionDescribeCacheParameterGroupsRequest.cs` |
| `DescribeCacheParameterGroupsError` | `src/AmazonElasticache/Errors/DescribeCacheParameterGroupsError.cs` |

### ModifyCacheParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCacheParameterGroup(ModifyCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyCacheParameterGroupError>> ModifyCacheParameterGroupAsResult(ModifyCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyCacheParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyCacheParameterGroupRequest` | `src/AmazonElasticache/Requests/CacheParameterGroupApi/ModifyCacheParameterGroupRequest.cs` |
| `ActionModifyCacheParameterGroupRequest` | `src/AmazonElasticache/Models/ActionModifyCacheParameterGroupRequest.cs` |
| `ModifyCacheParameterGroupError` | `src/AmazonElasticache/Errors/ModifyCacheParameterGroupError.cs` |

### ResetCacheParameterGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ResetCacheParameterGroup(ResetCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ResetCacheParameterGroupError>> ResetCacheParameterGroupAsResult(ResetCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetCacheParameterGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetCacheParameterGroupRequest` | `src/AmazonElasticache/Requests/CacheParameterGroupApi/ResetCacheParameterGroupRequest.cs` |
| `ActionResetCacheParameterGroupRequest` | `src/AmazonElasticache/Models/ActionResetCacheParameterGroupRequest.cs` |
| `ResetCacheParameterGroupError` | `src/AmazonElasticache/Errors/ResetCacheParameterGroupError.cs` |

