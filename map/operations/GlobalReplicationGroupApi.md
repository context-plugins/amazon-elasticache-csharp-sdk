<!-- Generated file — do not edit; regenerated with the SDK. -->

# GlobalReplicationGroupApi — operations

Accessor: `client.GlobalReplicationGroupApi` · Source: `src/AmazonElasticache/Api/GlobalReplicationGroupApi.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateGlobalReplicationGroup(CreateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateGlobalReplicationGroupError>> CreateGlobalReplicationGroupAsResult(CreateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/GlobalReplicationGroupApi/CreateGlobalReplicationGroupRequest.cs` |
| `ActionCreateGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionCreateGlobalReplicationGroupRequest.cs` |
| `CreateGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/CreateGlobalReplicationGroupError.cs` |

### DeleteGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteGlobalReplicationGroup(DeleteGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteGlobalReplicationGroupError>> DeleteGlobalReplicationGroupAsResult(DeleteGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/GlobalReplicationGroupApi/DeleteGlobalReplicationGroupRequest.cs` |
| `ActionDeleteGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionDeleteGlobalReplicationGroupRequest.cs` |
| `DeleteGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/DeleteGlobalReplicationGroupError.cs` |

### DescribeGlobalReplicationGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeGlobalReplicationGroups(DescribeGlobalReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeGlobalReplicationGroupsError>> DescribeGlobalReplicationGroupsAsResult(DescribeGlobalReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeGlobalReplicationGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeGlobalReplicationGroupsRequest` | `src/AmazonElasticache/Requests/GlobalReplicationGroupApi/DescribeGlobalReplicationGroupsRequest.cs` |
| `ActionDescribeGlobalReplicationGroupsRequest` | `src/AmazonElasticache/Models/ActionDescribeGlobalReplicationGroupsRequest.cs` |
| `DescribeGlobalReplicationGroupsError` | `src/AmazonElasticache/Errors/DescribeGlobalReplicationGroupsError.cs` |

### DisassociateGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DisassociateGlobalReplicationGroup(DisassociateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DisassociateGlobalReplicationGroupError>> DisassociateGlobalReplicationGroupAsResult(DisassociateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DisassociateGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DisassociateGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/GlobalReplicationGroupApi/DisassociateGlobalReplicationGroupRequest.cs` |
| `ActionDisassociateGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionDisassociateGlobalReplicationGroupRequest.cs` |
| `DisassociateGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/DisassociateGlobalReplicationGroupError.cs` |

### ModifyGlobalReplicationGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyGlobalReplicationGroup(ModifyGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyGlobalReplicationGroupError>> ModifyGlobalReplicationGroupAsResult(ModifyGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyGlobalReplicationGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyGlobalReplicationGroupRequest` | `src/AmazonElasticache/Requests/GlobalReplicationGroupApi/ModifyGlobalReplicationGroupRequest.cs` |
| `ActionModifyGlobalReplicationGroupRequest` | `src/AmazonElasticache/Models/ActionModifyGlobalReplicationGroupRequest.cs` |
| `ModifyGlobalReplicationGroupError` | `src/AmazonElasticache/Errors/ModifyGlobalReplicationGroupError.cs` |

