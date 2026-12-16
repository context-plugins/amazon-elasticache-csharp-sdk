<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserGroupApi — operations

Accessor: `client.UserGroupApi` · Source: `src/AmazonElasticache/Api/UserGroupApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUserGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUserGroup(CreateUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateUserGroupError>> CreateUserGroupAsResult(CreateUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUserGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserGroupRequest` | `src/AmazonElasticache/Requests/UserGroupApi/CreateUserGroupRequest.cs` |
| `ActionCreateUserGroupRequest` | `src/AmazonElasticache/Models/ActionCreateUserGroupRequest.cs` |
| `CreateUserGroupError` | `src/AmazonElasticache/Errors/CreateUserGroupError.cs` |

### DeleteUserGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUserGroup(DeleteUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteUserGroupError>> DeleteUserGroupAsResult(DeleteUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserGroupRequest` | `src/AmazonElasticache/Requests/UserGroupApi/DeleteUserGroupRequest.cs` |
| `ActionDeleteUserGroupRequest` | `src/AmazonElasticache/Models/ActionDeleteUserGroupRequest.cs` |
| `DeleteUserGroupError` | `src/AmazonElasticache/Errors/DeleteUserGroupError.cs` |

### DescribeUserGroups

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUserGroups(DescribeUserGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeUserGroupsError>> DescribeUserGroupsAsResult(DescribeUserGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUserGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUserGroupsRequest` | `src/AmazonElasticache/Requests/UserGroupApi/DescribeUserGroupsRequest.cs` |
| `ActionDescribeUserGroupsRequest` | `src/AmazonElasticache/Models/ActionDescribeUserGroupsRequest.cs` |
| `DescribeUserGroupsError` | `src/AmazonElasticache/Errors/DescribeUserGroupsError.cs` |

### ModifyUserGroup

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyUserGroup(ModifyUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyUserGroupError>> ModifyUserGroupAsResult(ModifyUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyUserGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyUserGroupRequest` | `src/AmazonElasticache/Requests/UserGroupApi/ModifyUserGroupRequest.cs` |
| `ActionModifyUserGroupRequest` | `src/AmazonElasticache/Models/ActionModifyUserGroupRequest.cs` |
| `ModifyUserGroupError` | `src/AmazonElasticache/Errors/ModifyUserGroupError.cs` |

