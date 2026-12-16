<!-- Generated file — do not edit; regenerated with the SDK. -->

# CacheSecurityGroupApi — operations

Accessor: `client.CacheSecurityGroupApi` · Source: `src/AmazonElasticache/Api/CacheSecurityGroupApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCacheSecurityGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCacheSecurityGroup(CreateCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCacheSecurityGroupError>> CreateCacheSecurityGroupAsResult(CreateCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCacheSecurityGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCacheSecurityGroupRequest` | `src/AmazonElasticache/Requests/CacheSecurityGroupApi/CreateCacheSecurityGroupRequest.cs` |
| `ActionCreateCacheSecurityGroupRequest` | `src/AmazonElasticache/Models/ActionCreateCacheSecurityGroupRequest.cs` |
| `CreateCacheSecurityGroupError` | `src/AmazonElasticache/Errors/CreateCacheSecurityGroupError.cs` |

### DeleteCacheSecurityGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCacheSecurityGroup(DeleteCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCacheSecurityGroupError>> DeleteCacheSecurityGroupAsResult(DeleteCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCacheSecurityGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCacheSecurityGroupRequest` | `src/AmazonElasticache/Requests/CacheSecurityGroupApi/DeleteCacheSecurityGroupRequest.cs` |
| `ActionDeleteCacheSecurityGroupRequest` | `src/AmazonElasticache/Models/ActionDeleteCacheSecurityGroupRequest.cs` |
| `DeleteCacheSecurityGroupError` | `src/AmazonElasticache/Errors/DeleteCacheSecurityGroupError.cs` |

### DescribeCacheSecurityGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCacheSecurityGroups(DescribeCacheSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCacheSecurityGroupsError>> DescribeCacheSecurityGroupsAsResult(DescribeCacheSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCacheSecurityGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCacheSecurityGroupsRequest` | `src/AmazonElasticache/Requests/CacheSecurityGroupApi/DescribeCacheSecurityGroupsRequest.cs` |
| `ActionDescribeCacheSecurityGroupsRequest` | `src/AmazonElasticache/Models/ActionDescribeCacheSecurityGroupsRequest.cs` |
| `DescribeCacheSecurityGroupsError` | `src/AmazonElasticache/Errors/DescribeCacheSecurityGroupsError.cs` |

