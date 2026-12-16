<!-- Generated file — do not edit; regenerated with the SDK. -->

# UpdateActionApi — operations

Accessor: `client.UpdateActionApi` · Source: `src/AmazonElasticache/Api/UpdateActionApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BatchApplyUpdateAction

- **Auth**: `options.Sigv4`
- **Signature**: `BatchApplyUpdateAction(BatchApplyUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchApplyUpdateActionError>> BatchApplyUpdateActionAsResult(BatchApplyUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchApplyUpdateActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchApplyUpdateActionRequest` | `src/AmazonElasticache/Requests/UpdateActionApi/BatchApplyUpdateActionRequest.cs` |
| `ActionBatchApplyUpdateActionRequest` | `src/AmazonElasticache/Models/ActionBatchApplyUpdateActionRequest.cs` |
| `BatchApplyUpdateActionError` | `src/AmazonElasticache/Errors/BatchApplyUpdateActionError.cs` |

### BatchStopUpdateAction

- **Auth**: `options.Sigv4`
- **Signature**: `BatchStopUpdateAction(BatchStopUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, BatchStopUpdateActionError>> BatchStopUpdateActionAsResult(BatchStopUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<BatchStopUpdateActionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BatchStopUpdateActionRequest` | `src/AmazonElasticache/Requests/UpdateActionApi/BatchStopUpdateActionRequest.cs` |
| `ActionBatchStopUpdateActionRequest` | `src/AmazonElasticache/Models/ActionBatchStopUpdateActionRequest.cs` |
| `BatchStopUpdateActionError` | `src/AmazonElasticache/Errors/BatchStopUpdateActionError.cs` |

### DescribeUpdateActions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeUpdateActions(DescribeUpdateActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, DescribeUpdateActionsError>> DescribeUpdateActionsAsResult(DescribeUpdateActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeUpdateActionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeUpdateActionsRequest` | `src/AmazonElasticache/Requests/UpdateActionApi/DescribeUpdateActionsRequest.cs` |
| `ActionDescribeUpdateActionsRequest` | `src/AmazonElasticache/Models/ActionDescribeUpdateActionsRequest.cs` |
| `DescribeUpdateActionsError` | `src/AmazonElasticache/Errors/DescribeUpdateActionsError.cs` |

