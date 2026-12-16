<!-- Generated file — do not edit; regenerated with the SDK. -->

# TagApi — operations

Accessor: `client.TagApi` · Source: `src/AmazonElasticache/Api/TagApi.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddTagsToResource

- **Auth**: `options.Sigv4`
- **Signature**: `AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, AddTagsToResourceError>> AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<AddTagsToResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddTagsToResourceRequest` | `src/AmazonElasticache/Requests/TagApi/AddTagsToResourceRequest.cs` |
| `ActionAddTagsToResourceRequest` | `src/AmazonElasticache/Models/ActionAddTagsToResourceRequest.cs` |
| `AddTagsToResourceError` | `src/AmazonElasticache/Errors/AddTagsToResourceError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, ListTagsForResourceError>> ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceRequest` | `src/AmazonElasticache/Requests/TagApi/ListTagsForResourceRequest.cs` |
| `ActionListTagsForResourceRequest` | `src/AmazonElasticache/Models/ActionListTagsForResourceRequest.cs` |
| `ListTagsForResourceError` | `src/AmazonElasticache/Errors/ListTagsForResourceError.cs` |

### RemoveTagsFromResource

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Result**: `Task<ApiResult<VoidResponse, RemoveTagsFromResourceError>> RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RemoveTagsFromResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveTagsFromResourceRequest` | `src/AmazonElasticache/Requests/TagApi/RemoveTagsFromResourceRequest.cs` |
| `ActionRemoveTagsFromResourceRequest` | `src/AmazonElasticache/Models/ActionRemoveTagsFromResourceRequest.cs` |
| `RemoveTagsFromResourceError` | `src/AmazonElasticache/Errors/RemoveTagsFromResourceError.cs` |

