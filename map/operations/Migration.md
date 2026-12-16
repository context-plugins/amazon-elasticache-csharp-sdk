<!-- Generated file — do not edit; regenerated with the SDK. -->

# Migration — operations

Accessor: `client.Migration` · Source: `src/AmazonElasticache/Api/Migration.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### StartMigration

- **Auth**: `options.Sigv4`
- **Signature**: `StartMigration(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StartMigrationError>> StartMigrationAsResult(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartMigrationRequest` | `src/AmazonElasticache/Requests/Migration/StartMigrationRequest.cs` |
| `ActionStartMigrationRequest` | `src/AmazonElasticache/Models/ActionStartMigrationRequest.cs` |
| `StartMigrationError` | `src/AmazonElasticache/Errors/StartMigrationError.cs` |

### StopMigration

- **Auth**: `options.Sigv4`
- **Signature**: `StopMigration(StopMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, StopMigrationError>> StopMigrationAsResult(StopMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopMigrationOperationRequest` | `src/AmazonElasticache/Requests/Migration/StopMigrationOperationRequest.cs` |
| `ActionStopMigrationRequest` | `src/AmazonElasticache/Models/ActionStopMigrationRequest.cs` |
| `StopMigrationError` | `src/AmazonElasticache/Errors/StopMigrationError.cs` |

### TestMigration

- **Auth**: `options.Sigv4`
- **Signature**: `TestMigration(TestMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, TestMigrationError>> TestMigrationAsResult(TestMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<TestMigrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TestMigrationRequest` | `src/AmazonElasticache/Requests/Migration/TestMigrationRequest.cs` |
| `ActionTestMigrationRequest` | `src/AmazonElasticache/Models/ActionTestMigrationRequest.cs` |
| `TestMigrationError` | `src/AmazonElasticache/Errors/TestMigrationError.cs` |

