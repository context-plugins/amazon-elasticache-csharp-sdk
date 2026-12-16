<!-- Generated file — do not edit; regenerated with the SDK. -->

# UserApi — operations

Accessor: `client.UserApi` · Source: `src/AmazonElasticache/Api/UserApi.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateUser

- **Auth**: `options.Sigv4`
- **Signature**: `CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, CreateUserError>> CreateUserAsResult(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateUserRequest` | `src/AmazonElasticache/Requests/UserApi/CreateUserRequest.cs` |
| `ActionCreateUserRequest` | `src/AmazonElasticache/Models/ActionCreateUserRequest.cs` |
| `CreateUserError` | `src/AmazonElasticache/Errors/CreateUserError.cs` |

### DeleteUser

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DeleteUserError>> DeleteUserAsResult(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserRequest` | `src/AmazonElasticache/Requests/UserApi/DeleteUserRequest.cs` |
| `ActionDeleteUserRequest` | `src/AmazonElasticache/Models/ActionDeleteUserRequest.cs` |
| `DeleteUserError` | `src/AmazonElasticache/Errors/DeleteUserError.cs` |

### DescribeUsers

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUsers(DescribeUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeUsersError>> DescribeUsersAsResult(DescribeUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUsersRequest` | `src/AmazonElasticache/Requests/UserApi/DescribeUsersRequest.cs` |
| `ActionDescribeUsersRequest` | `src/AmazonElasticache/Models/ActionDescribeUsersRequest.cs` |
| `DescribeUsersError` | `src/AmazonElasticache/Errors/DescribeUsersError.cs` |

### ModifyUser

- **Auth**: `options.Sigv4`
- **Signature**: `ModifyUser(ModifyUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ModifyUserError>> ModifyUserAsResult(ModifyUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ModifyUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ModifyUserRequest` | `src/AmazonElasticache/Requests/UserApi/ModifyUserRequest.cs` |
| `ActionModifyUserRequest` | `src/AmazonElasticache/Models/ActionModifyUserRequest.cs` |
| `ModifyUserError` | `src/AmazonElasticache/Errors/ModifyUserError.cs` |

