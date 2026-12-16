<!-- Generated file — do not edit; regenerated with the SDK. -->

# AmazonElasticacheApi — operations

Accessor: `client.AmazonElasticacheApi` · Source: `src/AmazonElasticache/Api/AmazonElasticacheApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCacheCluster

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCacheCluster(CreateCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateCacheClusterError>> CreateCacheClusterAsResult(CreateCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateCacheClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCacheClusterRequest` | `src/AmazonElasticache/Requests/AmazonElasticacheApi/CreateCacheClusterRequest.cs` |
| `ActionCreateCacheClusterRequest` | `src/AmazonElasticache/Models/ActionCreateCacheClusterRequest.cs` |
| `CreateCacheClusterError` | `src/AmazonElasticache/Errors/CreateCacheClusterError.cs` |

### CreateReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateReplicationGroup(CreateReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateReplicationGroupError>> CreateReplicationGroupAsResult(CreateReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateReplicationGroupRequest` | `src/AmazonElasticache/Requests/AmazonElasticacheApi/CreateReplicationGroupRequest.cs` |
| `ActionCreateReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionCreateReplicationGroupRequest.cs` |
| `CreateReplicationGroupError` | `src/AmazonElasticache/Errors/CreateReplicationGroupError.cs` |

### DeleteCacheCluster

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCacheCluster(DeleteCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteCacheClusterError>> DeleteCacheClusterAsResult(DeleteCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteCacheClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCacheClusterRequest` | `src/AmazonElasticache/Requests/AmazonElasticacheApi/DeleteCacheClusterRequest.cs` |
| `ActionDeleteCacheClusterRequest` | `src/AmazonElasticache/Models/ActionDeleteCacheClusterRequest.cs` |
| `DeleteCacheClusterError` | `src/AmazonElasticache/Errors/DeleteCacheClusterError.cs` |

### DescribeCacheClusters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCacheClusters(DescribeCacheClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCacheClustersError>> DescribeCacheClustersAsResult(DescribeCacheClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCacheClustersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCacheClustersRequest` | `src/AmazonElasticache/Requests/AmazonElasticacheApi/DescribeCacheClustersRequest.cs` |
| `ActionDescribeCacheClustersRequest` | `src/AmazonElasticache/Models/ActionDescribeCacheClustersRequest.cs` |
| `DescribeCacheClustersError` | `src/AmazonElasticache/Errors/DescribeCacheClustersError.cs` |

### DescribeReplicationGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReplicationGroups(DescribeReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReplicationGroupsError>> DescribeReplicationGroupsAsResult(DescribeReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReplicationGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReplicationGroupsRequest` | `src/AmazonElasticache/Requests/AmazonElasticacheApi/DescribeReplicationGroupsRequest.cs` |
| `ActionDescribeReplicationGroupsRequest` | `src/AmazonElasticache/Models/ActionDescribeReplicationGroupsRequest.cs` |
| `DescribeReplicationGroupsError` | `src/AmazonElasticache/Errors/DescribeReplicationGroupsError.cs` |

