<!-- Generated file — do not edit; regenerated with the SDK. -->

# CacheSubnetGroupApi — operations

Accessor: `client.CacheSubnetGroupApi` · Source: `src/AmazonElasticache/Api/CacheSubnetGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCacheSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCacheSubnetGroup(CreateCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateCacheSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCacheSubnetGroupRequest` | `src/AmazonElasticache/Requests/CacheSubnetGroupApi/CreateCacheSubnetGroupRequest.cs` |
| `ActionCreateCacheSubnetGroupRequest` | `src/AmazonElasticache/Models/ActionCreateCacheSubnetGroupRequest.cs` |
| `CreateCacheSubnetGroupError` | `src/AmazonElasticache/Errors/CreateCacheSubnetGroupError.cs` |

### DeleteCacheSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCacheSubnetGroup(DeleteCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCacheSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCacheSubnetGroupRequest` | `src/AmazonElasticache/Requests/CacheSubnetGroupApi/DeleteCacheSubnetGroupRequest.cs` |
| `ActionDeleteCacheSubnetGroupRequest` | `src/AmazonElasticache/Models/ActionDeleteCacheSubnetGroupRequest.cs` |
| `DeleteCacheSubnetGroupError` | `src/AmazonElasticache/Errors/DeleteCacheSubnetGroupError.cs` |

### DescribeCacheSubnetGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCacheSubnetGroups(DescribeCacheSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCacheSubnetGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCacheSubnetGroupsRequest` | `src/AmazonElasticache/Requests/CacheSubnetGroupApi/DescribeCacheSubnetGroupsRequest.cs` |
| `ActionDescribeCacheSubnetGroupsRequest` | `src/AmazonElasticache/Models/ActionDescribeCacheSubnetGroupsRequest.cs` |
| `DescribeCacheSubnetGroupsError` | `src/AmazonElasticache/Errors/DescribeCacheSubnetGroupsError.cs` |

### ModifyCacheSubnetGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCacheSubnetGroup(ModifyCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ModifyCacheSubnetGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyCacheSubnetGroupRequest` | `src/AmazonElasticache/Requests/CacheSubnetGroupApi/ModifyCacheSubnetGroupRequest.cs` |
| `ActionModifyCacheSubnetGroupRequest` | `src/AmazonElasticache/Models/ActionModifyCacheSubnetGroupRequest.cs` |
| `ModifyCacheSubnetGroupError` | `src/AmazonElasticache/Errors/ModifyCacheSubnetGroupError.cs` |

