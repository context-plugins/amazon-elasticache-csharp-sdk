<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonElasticache/Api/Operations.cs` · 27 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AuthorizeCacheSecurityGroupIngress

- **Auth**: `options.Sigv4`
- **Signature**: `AuthorizeCacheSecurityGroupIngress(AuthorizeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AuthorizeCacheSecurityGroupIngressError>> AuthorizeCacheSecurityGroupIngressAsResult(AuthorizeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AuthorizeCacheSecurityGroupIngressError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AuthorizeCacheSecurityGroupIngressRequest` | `src/AmazonElasticache/Requests/Operations/AuthorizeCacheSecurityGroupIngressRequest.cs` |
| `ActionAuthorizeCacheSecurityGroupIngressRequest` | `src/AmazonElasticache/Models/ActionAuthorizeCacheSecurityGroupIngressRequest.cs` |
| `AuthorizeCacheSecurityGroupIngressError` | `src/AmazonElasticache/Errors/AuthorizeCacheSecurityGroupIngressError.cs` |

### CompleteMigration

- **Auth**: `options.Sigv4`
- **Signature**: `CompleteMigration(CompleteMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CompleteMigrationError>> CompleteMigrationAsResult(CompleteMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CompleteMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CompleteMigrationRequest` | `src/AmazonElasticache/Requests/Operations/CompleteMigrationRequest.cs` |
| `ActionCompleteMigrationRequest` | `src/AmazonElasticache/Models/ActionCompleteMigrationRequest.cs` |
| `CompleteMigrationError` | `src/AmazonElasticache/Errors/CompleteMigrationError.cs` |

### CopyServerlessCacheSnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CopyServerlessCacheSnapshot(CopyServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopyServerlessCacheSnapshotError>> CopyServerlessCacheSnapshotAsResult(CopyServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopyServerlessCacheSnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopyServerlessCacheSnapshotOperationRequest` | `src/AmazonElasticache/Requests/Operations/CopyServerlessCacheSnapshotOperationRequest.cs` |
| `ActionCopyServerlessCacheSnapshotRequest` | `src/AmazonElasticache/Models/ActionCopyServerlessCacheSnapshotRequest.cs` |
| `CopyServerlessCacheSnapshotError` | `src/AmazonElasticache/Errors/CopyServerlessCacheSnapshotError.cs` |

### CopySnapshot

- **Auth**: `options.Sigv4`
- **Signature**: `CopySnapshot(CopySnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CopySnapshotError>> CopySnapshotAsResult(CopySnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CopySnapshotError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CopySnapshotRequest` | `src/AmazonElasticache/Requests/Operations/CopySnapshotRequest.cs` |
| `ActionCopySnapshotRequest` | `src/AmazonElasticache/Models/ActionCopySnapshotRequest.cs` |
| `CopySnapshotError` | `src/AmazonElasticache/Errors/CopySnapshotError.cs` |

### DecreaseNodeGroupsInGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DecreaseNodeGroupsInGlobalReplicationGroup(DecreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DecreaseNodeGroupsInGlobalReplicationGroupError>> DecreaseNodeGroupsInGlobalReplicationGroupAsResult(DecreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DecreaseNodeGroupsInGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecreaseNodeGroupsInGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/Operations/DecreaseNodeGroupsInGlobalReplicationGroupRequest.cs` |
| `ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest.cs` |
| `DecreaseNodeGroupsInGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/DecreaseNodeGroupsInGlobalReplicationGroupError.cs` |

### DecreaseReplicaCount

- **Auth**: `options.Sigv4`
- **Signature**: `DecreaseReplicaCount(DecreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DecreaseReplicaCountError>> DecreaseReplicaCountAsResult(DecreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DecreaseReplicaCountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DecreaseReplicaCountRequest` | `src/AmazonElasticache/Requests/Operations/DecreaseReplicaCountRequest.cs` |
| `ActionDecreaseReplicaCountRequest` | `src/AmazonElasticache/Models/ActionDecreaseReplicaCountRequest.cs` |
| `DecreaseReplicaCountError` | `src/AmazonElasticache/Errors/DecreaseReplicaCountError.cs` |

### DeleteReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteReplicationGroup(DeleteReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteReplicationGroupError>> DeleteReplicationGroupAsResult(DeleteReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteReplicationGroupRequest` | `src/AmazonElasticache/Requests/Operations/DeleteReplicationGroupRequest.cs` |
| `ActionDeleteReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionDeleteReplicationGroupRequest.cs` |
| `DeleteReplicationGroupError` | `src/AmazonElasticache/Errors/DeleteReplicationGroupError.cs` |

### DescribeCacheEngineVersions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCacheEngineVersions(DescribeCacheEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RawError>> DescribeCacheEngineVersionsAsResult(DescribeCacheEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RawError>` — **Case B**

| Type | Source |
| --- | --- |
| `DescribeCacheEngineVersionsRequest` | `src/AmazonElasticache/Requests/Operations/DescribeCacheEngineVersionsRequest.cs` |
| `ActionDescribeCacheEngineVersionsRequest` | `src/AmazonElasticache/Models/ActionDescribeCacheEngineVersionsRequest.cs` |

### DescribeCacheParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCacheParameters(DescribeCacheParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeCacheParametersError>> DescribeCacheParametersAsResult(DescribeCacheParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeCacheParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCacheParametersRequest` | `src/AmazonElasticache/Requests/Operations/DescribeCacheParametersRequest.cs` |
| `ActionDescribeCacheParametersRequest` | `src/AmazonElasticache/Models/ActionDescribeCacheParametersRequest.cs` |
| `DescribeCacheParametersError` | `src/AmazonElasticache/Errors/DescribeCacheParametersError.cs` |

### DescribeEngineDefaultParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEngineDefaultParameters(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEngineDefaultParametersError>> DescribeEngineDefaultParametersAsResult(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEngineDefaultParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEngineDefaultParametersRequest` | `src/AmazonElasticache/Requests/Operations/DescribeEngineDefaultParametersRequest.cs` |
| `ActionDescribeEngineDefaultParametersRequest` | `src/AmazonElasticache/Models/ActionDescribeEngineDefaultParametersRequest.cs` |
| `DescribeEngineDefaultParametersError` | `src/AmazonElasticache/Errors/DescribeEngineDefaultParametersError.cs` |

### DescribeEvents

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeEventsError>> DescribeEventsAsResult(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEventsRequest` | `src/AmazonElasticache/Requests/Operations/DescribeEventsRequest.cs` |
| `ActionDescribeEventsRequest` | `src/AmazonElasticache/Models/ActionDescribeEventsRequest.cs` |
| `DescribeEventsError` | `src/AmazonElasticache/Errors/DescribeEventsError.cs` |

### DescribeReservedCacheNodes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedCacheNodes(DescribeReservedCacheNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReservedCacheNodesError>> DescribeReservedCacheNodesAsResult(DescribeReservedCacheNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReservedCacheNodesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservedCacheNodesRequest` | `src/AmazonElasticache/Requests/Operations/DescribeReservedCacheNodesRequest.cs` |
| `ActionDescribeReservedCacheNodesRequest` | `src/AmazonElasticache/Models/ActionDescribeReservedCacheNodesRequest.cs` |
| `DescribeReservedCacheNodesError` | `src/AmazonElasticache/Errors/DescribeReservedCacheNodesError.cs` |

### DescribeReservedCacheNodesOfferings

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeReservedCacheNodesOfferings(DescribeReservedCacheNodesOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeReservedCacheNodesOfferingsError>> DescribeReservedCacheNodesOfferingsAsResult(DescribeReservedCacheNodesOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeReservedCacheNodesOfferingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeReservedCacheNodesOfferingsRequest` | `src/AmazonElasticache/Requests/Operations/DescribeReservedCacheNodesOfferingsRequest.cs` |
| `ActionDescribeReservedCacheNodesOfferingsRequest` | `src/AmazonElasticache/Models/ActionDescribeReservedCacheNodesOfferingsRequest.cs` |
| `DescribeReservedCacheNodesOfferingsError` | `src/AmazonElasticache/Errors/DescribeReservedCacheNodesOfferingsError.cs` |

### DescribeServiceUpdates

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServiceUpdates(DescribeServiceUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeServiceUpdatesError>> DescribeServiceUpdatesAsResult(DescribeServiceUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeServiceUpdatesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServiceUpdatesRequest` | `src/AmazonElasticache/Requests/Operations/DescribeServiceUpdatesRequest.cs` |
| `ActionDescribeServiceUpdatesRequest` | `src/AmazonElasticache/Models/ActionDescribeServiceUpdatesRequest.cs` |
| `DescribeServiceUpdatesError` | `src/AmazonElasticache/Errors/DescribeServiceUpdatesError.cs` |

### FailoverGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `FailoverGlobalReplicationGroup(FailoverGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, FailoverGlobalReplicationGroupError>> FailoverGlobalReplicationGroupAsResult(FailoverGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<FailoverGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `FailoverGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/Operations/FailoverGlobalReplicationGroupRequest.cs` |
| `ActionFailoverGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionFailoverGlobalReplicationGroupRequest.cs` |
| `FailoverGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/FailoverGlobalReplicationGroupError.cs` |

### IncreaseNodeGroupsInGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `IncreaseNodeGroupsInGlobalReplicationGroup(IncreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, IncreaseNodeGroupsInGlobalReplicationGroupError>> IncreaseNodeGroupsInGlobalReplicationGroupAsResult(IncreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<IncreaseNodeGroupsInGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IncreaseNodeGroupsInGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/Operations/IncreaseNodeGroupsInGlobalReplicationGroupRequest.cs` |
| `ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest.cs` |
| `IncreaseNodeGroupsInGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/IncreaseNodeGroupsInGlobalReplicationGroupError.cs` |

### IncreaseReplicaCount

- **Auth**: `options.Sigv4`
- **Signature**: `IncreaseReplicaCount(IncreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, IncreaseReplicaCountError>> IncreaseReplicaCountAsResult(IncreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<IncreaseReplicaCountError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IncreaseReplicaCountRequest` | `src/AmazonElasticache/Requests/Operations/IncreaseReplicaCountRequest.cs` |
| `ActionIncreaseReplicaCountRequest` | `src/AmazonElasticache/Models/ActionIncreaseReplicaCountRequest.cs` |
| `IncreaseReplicaCountError` | `src/AmazonElasticache/Errors/IncreaseReplicaCountError.cs` |

### ListAllowedNodeTypeModifications

- **Auth**: `options.Sigv4`
- **Signature**: `ListAllowedNodeTypeModifications(ListAllowedNodeTypeModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListAllowedNodeTypeModificationsError>> ListAllowedNodeTypeModificationsAsResult(ListAllowedNodeTypeModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListAllowedNodeTypeModificationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAllowedNodeTypeModificationsRequest` | `src/AmazonElasticache/Requests/Operations/ListAllowedNodeTypeModificationsRequest.cs` |
| `ActionListAllowedNodeTypeModificationsRequest` | `src/AmazonElasticache/Models/ActionListAllowedNodeTypeModificationsRequest.cs` |
| `ListAllowedNodeTypeModificationsError` | `src/AmazonElasticache/Errors/ListAllowedNodeTypeModificationsError.cs` |

### ModifyCacheCluster

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyCacheCluster(ModifyCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyCacheClusterError>> ModifyCacheClusterAsResult(ModifyCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyCacheClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyCacheClusterRequest` | `src/AmazonElasticache/Requests/Operations/ModifyCacheClusterRequest.cs` |
| `ActionModifyCacheClusterRequest` | `src/AmazonElasticache/Models/ActionModifyCacheClusterRequest.cs` |
| `ModifyCacheClusterError` | `src/AmazonElasticache/Errors/ModifyCacheClusterError.cs` |

### ModifyReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationGroup(ModifyReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationGroupError>> ModifyReplicationGroupAsResult(ModifyReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationGroupRequest` | `src/AmazonElasticache/Requests/Operations/ModifyReplicationGroupRequest.cs` |
| `ActionModifyReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionModifyReplicationGroupRequest.cs` |
| `ModifyReplicationGroupError` | `src/AmazonElasticache/Errors/ModifyReplicationGroupError.cs` |

### ModifyReplicationGroupShardConfiguration

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyReplicationGroupShardConfiguration(ModifyReplicationGroupShardConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyReplicationGroupShardConfigurationError>> ModifyReplicationGroupShardConfigurationAsResult(ModifyReplicationGroupShardConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyReplicationGroupShardConfigurationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyReplicationGroupShardConfigurationRequest` | `src/AmazonElasticache/Requests/Operations/ModifyReplicationGroupShardConfigurationRequest.cs` |
| `ActionModifyReplicationGroupShardConfigurationRequest` | `src/AmazonElasticache/Models/ActionModifyReplicationGroupShardConfigurationRequest.cs` |
| `ModifyReplicationGroupShardConfigurationError` | `src/AmazonElasticache/Errors/ModifyReplicationGroupShardConfigurationError.cs` |

### PrepareMigration

- **Auth**: `options.Sigv4`
- **Signature**: `PrepareMigration(PrepareMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PrepareMigrationError>> PrepareMigrationAsResult(PrepareMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PrepareMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PrepareMigrationOperationRequest` | `src/AmazonElasticache/Requests/Operations/PrepareMigrationOperationRequest.cs` |
| `ActionPrepareMigrationRequest` | `src/AmazonElasticache/Models/ActionPrepareMigrationRequest.cs` |
| `PrepareMigrationError` | `src/AmazonElasticache/Errors/PrepareMigrationError.cs` |

### PurchaseReservedCacheNodesOffering

- **Auth**: `options.Sigv4`
- **Signature**: `PurchaseReservedCacheNodesOffering(PurchaseReservedCacheNodesOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, PurchaseReservedCacheNodesOfferingError>> PurchaseReservedCacheNodesOfferingAsResult(PurchaseReservedCacheNodesOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<PurchaseReservedCacheNodesOfferingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PurchaseReservedCacheNodesOfferingRequest` | `src/AmazonElasticache/Requests/Operations/PurchaseReservedCacheNodesOfferingRequest.cs` |
| `ActionPurchaseReservedCacheNodesOfferingRequest` | `src/AmazonElasticache/Models/ActionPurchaseReservedCacheNodesOfferingRequest.cs` |
| `PurchaseReservedCacheNodesOfferingError` | `src/AmazonElasticache/Errors/PurchaseReservedCacheNodesOfferingError.cs` |

### RebalanceSlotsInGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `RebalanceSlotsInGlobalReplicationGroup(RebalanceSlotsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RebalanceSlotsInGlobalReplicationGroupError>> RebalanceSlotsInGlobalReplicationGroupAsResult(RebalanceSlotsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebalanceSlotsInGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebalanceSlotsInGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/Operations/RebalanceSlotsInGlobalReplicationGroupRequest.cs` |
| `ActionRebalanceSlotsInGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionRebalanceSlotsInGlobalReplicationGroupRequest.cs` |
| `RebalanceSlotsInGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/RebalanceSlotsInGlobalReplicationGroupError.cs` |

### RebootCacheCluster

- **Auth**: `options.Sigv4`
- **Signature**: `RebootCacheCluster(RebootCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RebootCacheClusterError>> RebootCacheClusterAsResult(RebootCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RebootCacheClusterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RebootCacheClusterRequest` | `src/AmazonElasticache/Requests/Operations/RebootCacheClusterRequest.cs` |
| `ActionRebootCacheClusterRequest` | `src/AmazonElasticache/Models/ActionRebootCacheClusterRequest.cs` |
| `RebootCacheClusterError` | `src/AmazonElasticache/Errors/RebootCacheClusterError.cs` |

### RevokeCacheSecurityGroupIngress

- **Auth**: `options.Sigv4`
- **Signature**: `RevokeCacheSecurityGroupIngress(RevokeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RevokeCacheSecurityGroupIngressError>> RevokeCacheSecurityGroupIngressAsResult(RevokeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RevokeCacheSecurityGroupIngressError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RevokeCacheSecurityGroupIngressRequest` | `src/AmazonElasticache/Requests/Operations/RevokeCacheSecurityGroupIngressRequest.cs` |
| `ActionRevokeCacheSecurityGroupIngressRequest` | `src/AmazonElasticache/Models/ActionRevokeCacheSecurityGroupIngressRequest.cs` |
| `RevokeCacheSecurityGroupIngressError` | `src/AmazonElasticache/Errors/RevokeCacheSecurityGroupIngressError.cs` |

### TestFailover

- **Auth**: `options.Sigv4`
- **Signature**: `TestFailover(TestFailoverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TestFailoverError>> TestFailoverAsResult(TestFailoverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestFailoverError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestFailoverRequest` | `src/AmazonElasticache/Requests/Operations/TestFailoverRequest.cs` |
| `ActionTestFailoverRequest` | `src/AmazonElasticache/Models/ActionTestFailoverRequest.cs` |
| `TestFailoverError` | `src/AmazonElasticache/Errors/TestFailoverError.cs` |

