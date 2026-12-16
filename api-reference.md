# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonElasticacheClient](src/AmazonElasticache/AmazonElasticacheClient.cs)

## AmazonElasticacheApi

> Source: [AmazonElasticacheApi](src/AmazonElasticache/Api/AmazonElasticacheApi.cs)

<details>
<summary><code>Task CreateCacheCluster(CreateCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a cluster. All nodes in the cluster run the same protocol-compliant cache engine software, either Memcached, Valkey or Redis OSS. This operation is not supported for Valkey or Redis OSS (cluster mode enabled) clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonElasticacheApi.CreateCacheCluster(new CreateCacheClusterRequest
    {
        Body = new ActionCreateCacheClusterRequest { CacheClusterId = "some example string" },
    });
}
catch (ApiException<CreateCacheClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonElasticacheApi.CreateCacheClusterAsResult(new CreateCacheClusterRequest
{
    Body = new ActionCreateCacheClusterRequest { CacheClusterId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCacheClusterRequest](src/AmazonElasticache/Requests/AmazonElasticacheApi/CreateCacheClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateCacheClusterError](src/AmazonElasticache/Errors/CreateCacheClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCacheClusterError&gt;&gt; CreateCacheClusterAsResult(CreateCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateReplicationGroup(CreateReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a Valkey or Redis OSS (cluster mode disabled) or a Valkey or Redis OSS (cluster mode enabled) replication group. This API can be used to create a standalone regional replication group or a secondary replication group associated with a Global datastore. A Valkey or Redis OSS (cluster mode disabled) replication group is a collection of nodes, where one of the nodes is a read/write primary and the others are read-only replicas. Writes to the primary are asynchronously propagated to the replicas. A Valkey or Redis OSS cluster-mode enabled cluster is comprised of from 1 to 90 shards (API/CLI: node groups). Each shard has a primary node and up to 5 read-only replica nodes. The configuration can range from 90 shards and 0 replicas to 15 shards and 5 replicas, which is the maximum number or replicas allowed. The node or shard limit can be increased to a maximum of 500 per cluster if the Valkey or Redis OSS engine version is 5.0.6 or higher. For example, you can choose to configure a 500 node cluster that ranges between 83 shards (one primary and 5 replicas per shard) and 500 shards (single primary and no replicas). Make sure there are enough available IP addresses to accommodate th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonElasticacheApi.CreateReplicationGroup(new CreateReplicationGroupRequest
    {
        Body = new ActionCreateReplicationGroupRequest
        {
            ReplicationGroupId = "some example string",
            ReplicationGroupDescription = "some example string",
        },
    });
}
catch (ApiException<CreateReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonElasticacheApi.CreateReplicationGroupAsResult(new CreateReplicationGroupRequest
{
    Body = new ActionCreateReplicationGroupRequest
    {
        ReplicationGroupId = "some example string",
        ReplicationGroupDescription = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateReplicationGroupRequest](src/AmazonElasticache/Requests/AmazonElasticacheApi/CreateReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateReplicationGroupError](src/AmazonElasticache/Errors/CreateReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateReplicationGroupError&gt;&gt; CreateReplicationGroupAsResult(CreateReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCacheCluster(DeleteCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a previously provisioned cluster. DeleteCacheCluster deletes all associated cache nodes, node endpoints and the cluster itself. When you receive a successful response from this operation, Amazon ElastiCache immediately begins deleting the cluster; you cannot cancel or revert this operation. This operation is not valid for: Valkey or Redis OSS (cluster mode enabled) clusters Valkey or Redis OSS (cluster mode disabled) clusters A cluster that is the last read replica of a replication group A cluster that is the primary node of a replication group A node group (shard) that has Multi-AZ mode enabled A cluster from a Valkey or Redis OSS (cluster mode enabled) replication group A cluster that is not in the available state

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonElasticacheApi.DeleteCacheCluster(new DeleteCacheClusterRequest
    {
        Body = new ActionDeleteCacheClusterRequest { CacheClusterId = "some example string" },
    });
}
catch (ApiException<DeleteCacheClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonElasticacheApi.DeleteCacheClusterAsResult(new DeleteCacheClusterRequest
{
    Body = new ActionDeleteCacheClusterRequest { CacheClusterId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCacheClusterRequest](src/AmazonElasticache/Requests/AmazonElasticacheApi/DeleteCacheClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteCacheClusterError](src/AmazonElasticache/Errors/DeleteCacheClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCacheClusterError&gt;&gt; DeleteCacheClusterAsResult(DeleteCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCacheClusters(DescribeCacheClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about all provisioned clusters if no cluster identifier is specified, or about a specific cache cluster if a cluster identifier is supplied. By default, abbreviated information about the clusters is returned. You can use the optional ShowCacheNodeInfo flag to retrieve detailed information about the cache nodes associated with the clusters. These details include the DNS address and port for the cache node endpoint. If the cluster is in the creating state, only cluster-level information is displayed until all of the nodes are successfully provisioned. If the cluster is in the deleting state, only cluster-level information is displayed. If cache nodes are currently being added to the cluster, node endpoint information and creation time for the additional nodes are not displayed until they are completely provisioned. When the cluster state is available, the cluster is ready for use. If cache nodes are currently being removed from the cluster, no endpoint information for the removed nodes is displayed.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonElasticacheApi.DescribeCacheClusters(new DescribeCacheClustersRequest
    {
        Body = new ActionDescribeCacheClustersRequest(),
    });
}
catch (ApiException<DescribeCacheClustersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonElasticacheApi.DescribeCacheClustersAsResult(new DescribeCacheClustersRequest
{
    Body = new ActionDescribeCacheClustersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCacheClustersRequest](src/AmazonElasticache/Requests/AmazonElasticacheApi/DescribeCacheClustersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeCacheClustersError](src/AmazonElasticache/Errors/DescribeCacheClustersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCacheClustersError&gt;&gt; DescribeCacheClustersAsResult(DescribeCacheClustersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReplicationGroups(DescribeReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a particular replication group. If no identifier is specified, DescribeReplicationGroups returns information about all replication groups. This operation is valid for Valkey or Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AmazonElasticacheApi.DescribeReplicationGroups(new DescribeReplicationGroupsRequest
    {
        Body = new ActionDescribeReplicationGroupsRequest(),
    });
}
catch (ApiException<DescribeReplicationGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.AmazonElasticacheApi.DescribeReplicationGroupsAsResult(new DescribeReplicationGroupsRequest
{
    Body = new ActionDescribeReplicationGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReplicationGroupsRequest](src/AmazonElasticache/Requests/AmazonElasticacheApi/DescribeReplicationGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeReplicationGroupsError](src/AmazonElasticache/Errors/DescribeReplicationGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReplicationGroupsError&gt;&gt; DescribeReplicationGroupsAsResult(DescribeReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CacheParameterGroupApi

> Source: [CacheParameterGroupApi](src/AmazonElasticache/Api/CacheParameterGroupApi.cs)

<details>
<summary><code>Task CreateCacheParameterGroup(CreateCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new Amazon ElastiCache cache parameter group. An ElastiCache cache parameter group is a collection of parameters and their values that are applied to all of the nodes in any cluster or replication group using the CacheParameterGroup. A newly created CacheParameterGroup is an exact duplicate of the default parameter group for the CacheParameterGroupFamily. To customize the newly created CacheParameterGroup you can change the values of specific parameters. For more information, see: ModifyCacheParameterGroup in the ElastiCache API Reference. Parameters and Parameter Groups in the ElastiCache User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheParameterGroupApi.CreateCacheParameterGroup(new CreateCacheParameterGroupRequest
    {
        Body = new ActionCreateCacheParameterGroupRequest
        {
            CacheParameterGroupName = "some example string",
            CacheParameterGroupFamily = "some example string",
            Description = "some example string",
        },
    });
}
catch (ApiException<CreateCacheParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheParameterGroupApi.CreateCacheParameterGroupAsResult(new CreateCacheParameterGroupRequest
{
    Body = new ActionCreateCacheParameterGroupRequest
    {
        CacheParameterGroupName = "some example string",
        CacheParameterGroupFamily = "some example string",
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCacheParameterGroupRequest](src/AmazonElasticache/Requests/CacheParameterGroupApi/CreateCacheParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateCacheParameterGroupError](src/AmazonElasticache/Errors/CreateCacheParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCacheParameterGroupError&gt;&gt; CreateCacheParameterGroupAsResult(CreateCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCacheParameterGroup(DeleteCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes the specified cache parameter group. You cannot delete a cache parameter group if it is associated with any cache clusters. You cannot delete the default cache parameter groups in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheParameterGroupApi.DeleteCacheParameterGroup(new DeleteCacheParameterGroupRequest
    {
        Body = new ActionDeleteCacheParameterGroupRequest { CacheParameterGroupName = "some example string" },
    });
}
catch (ApiException<DeleteCacheParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheParameterGroupApi.DeleteCacheParameterGroupAsResult(new DeleteCacheParameterGroupRequest
{
    Body = new ActionDeleteCacheParameterGroupRequest { CacheParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCacheParameterGroupRequest](src/AmazonElasticache/Requests/CacheParameterGroupApi/DeleteCacheParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteCacheParameterGroupError](src/AmazonElasticache/Errors/DeleteCacheParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCacheParameterGroupError&gt;&gt; DeleteCacheParameterGroupAsResult(DeleteCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCacheParameterGroups(DescribeCacheParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of cache parameter group descriptions. If a cache parameter group name is specified, the list contains only the descriptions for that group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheParameterGroupApi.DescribeCacheParameterGroups(new DescribeCacheParameterGroupsRequest
    {
        Body = new ActionDescribeCacheParameterGroupsRequest(),
    });
}
catch (ApiException<DescribeCacheParameterGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheParameterGroupApi.DescribeCacheParameterGroupsAsResult(
    new DescribeCacheParameterGroupsRequest { Body = new ActionDescribeCacheParameterGroupsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCacheParameterGroupsRequest](src/AmazonElasticache/Requests/CacheParameterGroupApi/DescribeCacheParameterGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeCacheParameterGroupsError](src/AmazonElasticache/Errors/DescribeCacheParameterGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCacheParameterGroupsError&gt;&gt; DescribeCacheParameterGroupsAsResult(DescribeCacheParameterGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyCacheParameterGroup(ModifyCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a cache parameter group. You can modify up to 20 parameters in a single request by submitting a list parameter name and value pairs.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheParameterGroupApi.ModifyCacheParameterGroup(new ModifyCacheParameterGroupRequest
    {
        Body = new ActionModifyCacheParameterGroupRequest
        {
            CacheParameterGroupName = "some example string",
            ParameterNameValues = [new ParameterNameValue()],
        },
    });
}
catch (ApiException<ModifyCacheParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheParameterGroupApi.ModifyCacheParameterGroupAsResult(new ModifyCacheParameterGroupRequest
{
    Body = new ActionModifyCacheParameterGroupRequest
    {
        CacheParameterGroupName = "some example string",
        ParameterNameValues = [new ParameterNameValue()],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyCacheParameterGroupRequest](src/AmazonElasticache/Requests/CacheParameterGroupApi/ModifyCacheParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyCacheParameterGroupError](src/AmazonElasticache/Errors/ModifyCacheParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyCacheParameterGroupError&gt;&gt; ModifyCacheParameterGroupAsResult(ModifyCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ResetCacheParameterGroup(ResetCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the parameters of a cache parameter group to the engine or system default value. You can reset specific parameters by submitting a list of parameter names. To reset the entire cache parameter group, specify the ResetAllParameters and CacheParameterGroupName parameters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheParameterGroupApi.ResetCacheParameterGroup(new ResetCacheParameterGroupRequest
    {
        Body = new ActionResetCacheParameterGroupRequest { CacheParameterGroupName = "some example string" },
    });
}
catch (ApiException<ResetCacheParameterGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheParameterGroupApi.ResetCacheParameterGroupAsResult(new ResetCacheParameterGroupRequest
{
    Body = new ActionResetCacheParameterGroupRequest { CacheParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetCacheParameterGroupRequest](src/AmazonElasticache/Requests/CacheParameterGroupApi/ResetCacheParameterGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ResetCacheParameterGroupError](src/AmazonElasticache/Errors/ResetCacheParameterGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ResetCacheParameterGroupError&gt;&gt; ResetCacheParameterGroupAsResult(ResetCacheParameterGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CacheSecurityGroupApi

> Source: [CacheSecurityGroupApi](src/AmazonElasticache/Api/CacheSecurityGroupApi.cs)

<details>
<summary><code>Task CreateCacheSecurityGroup(CreateCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new cache security group. Use a cache security group to control access to one or more clusters. Cache security groups are only used when you are creating a cluster outside of an Amazon Virtual Private Cloud (Amazon VPC). If you are creating a cluster inside of a VPC, use a cache subnet group instead. For more information, see CreateCacheSubnetGroup.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSecurityGroupApi.CreateCacheSecurityGroup(new CreateCacheSecurityGroupRequest
    {
        Body = new ActionCreateCacheSecurityGroupRequest
        {
            CacheSecurityGroupName = "some example string",
            Description = "some example string",
        },
    });
}
catch (ApiException<CreateCacheSecurityGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSecurityGroupApi.CreateCacheSecurityGroupAsResult(new CreateCacheSecurityGroupRequest
{
    Body = new ActionCreateCacheSecurityGroupRequest
    {
        CacheSecurityGroupName = "some example string",
        Description = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCacheSecurityGroupRequest](src/AmazonElasticache/Requests/CacheSecurityGroupApi/CreateCacheSecurityGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateCacheSecurityGroupError](src/AmazonElasticache/Errors/CreateCacheSecurityGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCacheSecurityGroupError&gt;&gt; CreateCacheSecurityGroupAsResult(CreateCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCacheSecurityGroup(DeleteCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a cache security group. You cannot delete a cache security group if it is associated with any clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSecurityGroupApi.DeleteCacheSecurityGroup(new DeleteCacheSecurityGroupRequest
    {
        Body = new ActionDeleteCacheSecurityGroupRequest { CacheSecurityGroupName = "some example string" },
    });
}
catch (ApiException<DeleteCacheSecurityGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSecurityGroupApi.DeleteCacheSecurityGroupAsResult(new DeleteCacheSecurityGroupRequest
{
    Body = new ActionDeleteCacheSecurityGroupRequest { CacheSecurityGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCacheSecurityGroupRequest](src/AmazonElasticache/Requests/CacheSecurityGroupApi/DeleteCacheSecurityGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteCacheSecurityGroupError](src/AmazonElasticache/Errors/DeleteCacheSecurityGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCacheSecurityGroupError&gt;&gt; DeleteCacheSecurityGroupAsResult(DeleteCacheSecurityGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCacheSecurityGroups(DescribeCacheSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of cache security group descriptions. If a cache security group name is specified, the list contains only the description of that group. This applicable only when you have ElastiCache in Classic setup

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSecurityGroupApi.DescribeCacheSecurityGroups(new DescribeCacheSecurityGroupsRequest
    {
        Body = new ActionDescribeCacheSecurityGroupsRequest(),
    });
}
catch (ApiException<DescribeCacheSecurityGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSecurityGroupApi.DescribeCacheSecurityGroupsAsResult(
    new DescribeCacheSecurityGroupsRequest { Body = new ActionDescribeCacheSecurityGroupsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCacheSecurityGroupsRequest](src/AmazonElasticache/Requests/CacheSecurityGroupApi/DescribeCacheSecurityGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeCacheSecurityGroupsError](src/AmazonElasticache/Errors/DescribeCacheSecurityGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCacheSecurityGroupsError&gt;&gt; DescribeCacheSecurityGroupsAsResult(DescribeCacheSecurityGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CacheSubnetGroupApi

> Source: [CacheSubnetGroupApi](src/AmazonElasticache/Api/CacheSubnetGroupApi.cs)

<details>
<summary><code>Task CreateCacheSubnetGroup(CreateCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new cache subnet group. Use this parameter only when you are creating a cluster in an Amazon Virtual Private Cloud (Amazon VPC).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSubnetGroupApi.CreateCacheSubnetGroup(new CreateCacheSubnetGroupRequest
    {
        Body = new ActionCreateCacheSubnetGroupRequest
        {
            CacheSubnetGroupName = "some example string",
            CacheSubnetGroupDescription = "some example string",
            SubnetIds = ["some example string"],
        },
    });
}
catch (ApiException<CreateCacheSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSubnetGroupApi.CreateCacheSubnetGroupAsResult(new CreateCacheSubnetGroupRequest
{
    Body = new ActionCreateCacheSubnetGroupRequest
    {
        CacheSubnetGroupName = "some example string",
        CacheSubnetGroupDescription = "some example string",
        SubnetIds = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCacheSubnetGroupRequest](src/AmazonElasticache/Requests/CacheSubnetGroupApi/CreateCacheSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateCacheSubnetGroupError](src/AmazonElasticache/Errors/CreateCacheSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateCacheSubnetGroupError&gt;&gt; CreateCacheSubnetGroupAsResult(CreateCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCacheSubnetGroup(DeleteCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a cache subnet group. You cannot delete a default cache subnet group or one that is associated with any clusters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSubnetGroupApi.DeleteCacheSubnetGroup(new DeleteCacheSubnetGroupRequest
    {
        Body = new ActionDeleteCacheSubnetGroupRequest { CacheSubnetGroupName = "some example string" },
    });
}
catch (ApiException<DeleteCacheSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSubnetGroupApi.DeleteCacheSubnetGroupAsResult(new DeleteCacheSubnetGroupRequest
{
    Body = new ActionDeleteCacheSubnetGroupRequest { CacheSubnetGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCacheSubnetGroupRequest](src/AmazonElasticache/Requests/CacheSubnetGroupApi/DeleteCacheSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteCacheSubnetGroupError](src/AmazonElasticache/Errors/DeleteCacheSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteCacheSubnetGroupError&gt;&gt; DeleteCacheSubnetGroupAsResult(DeleteCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCacheSubnetGroups(DescribeCacheSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of cache subnet group descriptions. If a subnet group name is specified, the list contains only the description of that group. This is applicable only when you have ElastiCache in VPC setup. All ElastiCache clusters now launch in VPC by default.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSubnetGroupApi.DescribeCacheSubnetGroups(new DescribeCacheSubnetGroupsRequest
    {
        Body = new ActionDescribeCacheSubnetGroupsRequest(),
    });
}
catch (ApiException<DescribeCacheSubnetGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSubnetGroupApi.DescribeCacheSubnetGroupsAsResult(new DescribeCacheSubnetGroupsRequest
{
    Body = new ActionDescribeCacheSubnetGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCacheSubnetGroupsRequest](src/AmazonElasticache/Requests/CacheSubnetGroupApi/DescribeCacheSubnetGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeCacheSubnetGroupsError](src/AmazonElasticache/Errors/DescribeCacheSubnetGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCacheSubnetGroupsError&gt;&gt; DescribeCacheSubnetGroupsAsResult(DescribeCacheSubnetGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyCacheSubnetGroup(ModifyCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies an existing cache subnet group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CacheSubnetGroupApi.ModifyCacheSubnetGroup(new ModifyCacheSubnetGroupRequest
    {
        Body = new ActionModifyCacheSubnetGroupRequest { CacheSubnetGroupName = "some example string" },
    });
}
catch (ApiException<ModifyCacheSubnetGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.CacheSubnetGroupApi.ModifyCacheSubnetGroupAsResult(new ModifyCacheSubnetGroupRequest
{
    Body = new ActionModifyCacheSubnetGroupRequest { CacheSubnetGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyCacheSubnetGroupRequest](src/AmazonElasticache/Requests/CacheSubnetGroupApi/ModifyCacheSubnetGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyCacheSubnetGroupError](src/AmazonElasticache/Errors/ModifyCacheSubnetGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyCacheSubnetGroupError&gt;&gt; ModifyCacheSubnetGroupAsResult(ModifyCacheSubnetGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## GlobalReplicationGroupApi

> Source: [GlobalReplicationGroupApi](src/AmazonElasticache/Api/GlobalReplicationGroupApi.cs)

<details>
<summary><code>Task CreateGlobalReplicationGroup(CreateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Global Datastore offers fully managed, fast, reliable and secure cross-region replication. Using Global Datastore with Valkey or Redis OSS, you can create cross-region read replica clusters for ElastiCache to enable low-latency reads and disaster recovery across regions. For more information, see Replication Across Regions Using Global Datastore. The GlobalReplicationGroupIdSuffix is the name of the Global datastore. The PrimaryReplicationGroupId represents the name of the primary cluster that accepts writes and will replicate updates to the secondary cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalReplicationGroupApi.CreateGlobalReplicationGroup(new CreateGlobalReplicationGroupRequest
    {
        Body = new ActionCreateGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupIdSuffix = "some example string",
            PrimaryReplicationGroupId = "some example string",
        },
    });
}
catch (ApiException<CreateGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalReplicationGroupApi.CreateGlobalReplicationGroupAsResult(
    new CreateGlobalReplicationGroupRequest
    {
        Body = new ActionCreateGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupIdSuffix = "some example string",
            PrimaryReplicationGroupId = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/GlobalReplicationGroupApi/CreateGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateGlobalReplicationGroupError](src/AmazonElasticache/Errors/CreateGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateGlobalReplicationGroupError&gt;&gt; CreateGlobalReplicationGroupAsResult(CreateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteGlobalReplicationGroup(DeleteGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deleting a Global datastore is a two-step process: First, you must DisassociateGlobalReplicationGroup to remove the secondary clusters in the Global datastore. Once the Global datastore contains only the primary cluster, you can use the DeleteGlobalReplicationGroup API to delete the Global datastore while retainining the primary cluster using RetainPrimaryReplicationGroup=true. Since the Global Datastore has only a primary cluster, you can delete the Global Datastore while retaining the primary by setting RetainPrimaryReplicationGroup=true. The primary cluster is never deleted when deleting a Global Datastore. It can only be deleted when it no longer is associated with any Global Datastore. When you receive a successful response from this operation, Amazon ElastiCache immediately begins deleting the selected resources; you cannot cancel or revert this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalReplicationGroupApi.DeleteGlobalReplicationGroup(new DeleteGlobalReplicationGroupRequest
    {
        Body = new ActionDeleteGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            RetainPrimaryReplicationGroup = true,
        },
    });
}
catch (ApiException<DeleteGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalReplicationGroupApi.DeleteGlobalReplicationGroupAsResult(
    new DeleteGlobalReplicationGroupRequest
    {
        Body = new ActionDeleteGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            RetainPrimaryReplicationGroup = true,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/GlobalReplicationGroupApi/DeleteGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteGlobalReplicationGroupError](src/AmazonElasticache/Errors/DeleteGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteGlobalReplicationGroupError&gt;&gt; DeleteGlobalReplicationGroupAsResult(DeleteGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeGlobalReplicationGroups(DescribeGlobalReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a particular global replication group. If no identifier is specified, returns information about all Global datastores.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalReplicationGroupApi.DescribeGlobalReplicationGroups(new DescribeGlobalReplicationGroupsRequest
    {
        Body = new ActionDescribeGlobalReplicationGroupsRequest(),
    });
}
catch (ApiException<DescribeGlobalReplicationGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalReplicationGroupApi.DescribeGlobalReplicationGroupsAsResult(
    new DescribeGlobalReplicationGroupsRequest { Body = new ActionDescribeGlobalReplicationGroupsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeGlobalReplicationGroupsRequest](src/AmazonElasticache/Requests/GlobalReplicationGroupApi/DescribeGlobalReplicationGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeGlobalReplicationGroupsError](src/AmazonElasticache/Errors/DescribeGlobalReplicationGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeGlobalReplicationGroupsError&gt;&gt; DescribeGlobalReplicationGroupsAsResult(DescribeGlobalReplicationGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DisassociateGlobalReplicationGroup(DisassociateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove a secondary cluster from the Global datastore using the Global datastore name. The secondary cluster will no longer receive updates from the primary cluster, but will remain as a standalone cluster in that Amazon region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalReplicationGroupApi.DisassociateGlobalReplicationGroup(
        new DisassociateGlobalReplicationGroupRequest
        {
            Body = new ActionDisassociateGlobalReplicationGroupRequest
            {
                GlobalReplicationGroupId = "some example string",
                ReplicationGroupId = "some example string",
                ReplicationGroupRegion = "some example string",
            },
        });
}
catch (ApiException<DisassociateGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalReplicationGroupApi.DisassociateGlobalReplicationGroupAsResult(
    new DisassociateGlobalReplicationGroupRequest
    {
        Body = new ActionDisassociateGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            ReplicationGroupId = "some example string",
            ReplicationGroupRegion = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DisassociateGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/GlobalReplicationGroupApi/DisassociateGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DisassociateGlobalReplicationGroupError](src/AmazonElasticache/Errors/DisassociateGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DisassociateGlobalReplicationGroupError&gt;&gt; DisassociateGlobalReplicationGroupAsResult(DisassociateGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyGlobalReplicationGroup(ModifyGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings for a Global datastore.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.GlobalReplicationGroupApi.ModifyGlobalReplicationGroup(new ModifyGlobalReplicationGroupRequest
    {
        Body = new ActionModifyGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            ApplyImmediately = true,
        },
    });
}
catch (ApiException<ModifyGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.GlobalReplicationGroupApi.ModifyGlobalReplicationGroupAsResult(
    new ModifyGlobalReplicationGroupRequest
    {
        Body = new ActionModifyGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            ApplyImmediately = true,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/GlobalReplicationGroupApi/ModifyGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyGlobalReplicationGroupError](src/AmazonElasticache/Errors/ModifyGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyGlobalReplicationGroupError&gt;&gt; ModifyGlobalReplicationGroupAsResult(ModifyGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Migration

> Source: [Migration](src/AmazonElasticache/Api/Migration.cs)

<details>
<summary><code>Task StartMigration(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Starts the migration of data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Migration.StartMigration(new StartMigrationRequest { Body = new ActionStartMigrationRequest() });
}
catch (ApiException<StartMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Migration.StartMigrationAsResult(new StartMigrationRequest
{
    Body = new ActionStartMigrationRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartMigrationRequest](src/AmazonElasticache/Requests/Migration/StartMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[StartMigrationError](src/AmazonElasticache/Errors/StartMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StartMigrationError&gt;&gt; StartMigrationAsResult(StartMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task StopMigration(StopMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops an ongoing data sync between the source and the serverless cache. The migration remains open and the data sync can be restarted. This operation is valid only while the migration is syncing; during cutover it returns InvalidServerlessCacheStateFault.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Migration.StopMigration(new StopMigrationOperationRequest
    {
        Body = new ActionStopMigrationRequest { ServerlessCacheName = "some example string" },
    });
}
catch (ApiException<StopMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Migration.StopMigrationAsResult(new StopMigrationOperationRequest
{
    Body = new ActionStopMigrationRequest { ServerlessCacheName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopMigrationOperationRequest](src/AmazonElasticache/Requests/Migration/StopMigrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[StopMigrationError](src/AmazonElasticache/Errors/StopMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, StopMigrationError&gt;&gt; StopMigrationAsResult(StopMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestMigration(TestMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Async API to test connection between source and target replication group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Migration.TestMigration(new TestMigrationRequest
    {
        Body = new ActionTestMigrationRequest
        {
            ReplicationGroupId = "some example string",
            CustomerNodeEndpointList = [new CustomerNodeEndpoint()],
        },
    });
}
catch (ApiException<TestMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Migration.TestMigrationAsResult(new TestMigrationRequest
{
    Body = new ActionTestMigrationRequest
    {
        ReplicationGroupId = "some example string",
        CustomerNodeEndpointList = [new CustomerNodeEndpoint()],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestMigrationRequest](src/AmazonElasticache/Requests/Migration/TestMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[TestMigrationError](src/AmazonElasticache/Errors/TestMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestMigrationError&gt;&gt; TestMigrationAsResult(TestMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonElasticache/Api/Operations.cs)

<details>
<summary><code>Task AuthorizeCacheSecurityGroupIngress(AuthorizeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows network ingress to a cache security group. Applications using ElastiCache must be running on Amazon EC2, and Amazon EC2 security groups are used as the authorization mechanism. You cannot authorize ingress from an Amazon EC2 security group in one region to an ElastiCache cluster in another region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AuthorizeCacheSecurityGroupIngress(new AuthorizeCacheSecurityGroupIngressRequest
    {
        Body = new ActionAuthorizeCacheSecurityGroupIngressRequest
        {
            CacheSecurityGroupName = "some example string",
            Ec2SecurityGroupName = "some example string",
            Ec2SecurityGroupOwnerId = "some example string",
        },
    });
}
catch (ApiException<AuthorizeCacheSecurityGroupIngressError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.AuthorizeCacheSecurityGroupIngressAsResult(
    new AuthorizeCacheSecurityGroupIngressRequest
    {
        Body = new ActionAuthorizeCacheSecurityGroupIngressRequest
        {
            CacheSecurityGroupName = "some example string",
            Ec2SecurityGroupName = "some example string",
            Ec2SecurityGroupOwnerId = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AuthorizeCacheSecurityGroupIngressRequest](src/AmazonElasticache/Requests/Operations/AuthorizeCacheSecurityGroupIngressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[AuthorizeCacheSecurityGroupIngressError](src/AmazonElasticache/Errors/AuthorizeCacheSecurityGroupIngressError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AuthorizeCacheSecurityGroupIngressError&gt;&gt; AuthorizeCacheSecurityGroupIngressAsResult(AuthorizeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CompleteMigration(CompleteMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Completes the migration of data.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CompleteMigration(new CompleteMigrationRequest
    {
        Body = new ActionCompleteMigrationRequest(),
    });
}
catch (ApiException<CompleteMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CompleteMigrationAsResult(new CompleteMigrationRequest
{
    Body = new ActionCompleteMigrationRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CompleteMigrationRequest](src/AmazonElasticache/Requests/Operations/CompleteMigrationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CompleteMigrationError](src/AmazonElasticache/Errors/CompleteMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CompleteMigrationError&gt;&gt; CompleteMigrationAsResult(CompleteMigrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopyServerlessCacheSnapshot(CopyServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a copy of an existing serverless cache’s snapshot. Available for Valkey, Redis OSS and Serverless Memcached only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopyServerlessCacheSnapshot(new CopyServerlessCacheSnapshotOperationRequest
    {
        Body = new ActionCopyServerlessCacheSnapshotRequest
        {
            SourceServerlessCacheSnapshotName = "some example string",
            TargetServerlessCacheSnapshotName = "some example string",
        },
    });
}
catch (ApiException<CopyServerlessCacheSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopyServerlessCacheSnapshotAsResult(new CopyServerlessCacheSnapshotOperationRequest
{
    Body = new ActionCopyServerlessCacheSnapshotRequest
    {
        SourceServerlessCacheSnapshotName = "some example string",
        TargetServerlessCacheSnapshotName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopyServerlessCacheSnapshotOperationRequest](src/AmazonElasticache/Requests/Operations/CopyServerlessCacheSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CopyServerlessCacheSnapshotError](src/AmazonElasticache/Errors/CopyServerlessCacheSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopyServerlessCacheSnapshotError&gt;&gt; CopyServerlessCacheSnapshotAsResult(CopyServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CopySnapshot(CopySnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Makes a copy of an existing snapshot. This operation is valid for Valkey or Redis OSS only. Users or groups that have permissions to use the CopySnapshot operation can create their own Amazon S3 buckets and copy snapshots to it. To control access to your snapshots, use an IAM policy to control who has the ability to use the CopySnapshot operation. For more information about using IAM to control the use of ElastiCache operations, see Exporting Snapshots and Authentication & Access Control. You could receive the following error messages. Error Messages Error Message: The S3 bucket %s is outside of the region. Solution: Create an Amazon S3 bucket in the same region as your snapshot. For more information, see Step 1: Create an Amazon S3 Bucket in the ElastiCache User Guide. Error Message: The S3 bucket %s does not exist. Solution: Create an Amazon S3 bucket in the same region as your snapshot. For more information, see Step 1: Create an Amazon S3 Bucket in the ElastiCache User Guide. Error Message: The S3 bucket %s is not owned by the authenticated user. Solution: Create an Amazon S3 bucket in the same region as your snapshot. For more information, see Step 1: Create an Amazon S3 Bucke

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.CopySnapshot(new CopySnapshotRequest
    {
        Body = new ActionCopySnapshotRequest
        {
            SourceSnapshotName = "some example string",
            TargetSnapshotName = "some example string",
        },
    });
}
catch (ApiException<CopySnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.CopySnapshotAsResult(new CopySnapshotRequest
{
    Body = new ActionCopySnapshotRequest
    {
        SourceSnapshotName = "some example string",
        TargetSnapshotName = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CopySnapshotRequest](src/AmazonElasticache/Requests/Operations/CopySnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CopySnapshotError](src/AmazonElasticache/Errors/CopySnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CopySnapshotError&gt;&gt; CopySnapshotAsResult(CopySnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DecreaseNodeGroupsInGlobalReplicationGroup(DecreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Decreases the number of node groups in a Global datastore

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DecreaseNodeGroupsInGlobalReplicationGroup(
        new DecreaseNodeGroupsInGlobalReplicationGroupRequest
        {
            Body = new ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest
            {
                GlobalReplicationGroupId = "some example string",
                NodeGroupCount = 1,
                ApplyImmediately = true,
            },
        });
}
catch (ApiException<DecreaseNodeGroupsInGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DecreaseNodeGroupsInGlobalReplicationGroupAsResult(
    new DecreaseNodeGroupsInGlobalReplicationGroupRequest
    {
        Body = new ActionDecreaseNodeGroupsInGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            NodeGroupCount = 1,
            ApplyImmediately = true,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DecreaseNodeGroupsInGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/Operations/DecreaseNodeGroupsInGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DecreaseNodeGroupsInGlobalReplicationGroupError](src/AmazonElasticache/Errors/DecreaseNodeGroupsInGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DecreaseNodeGroupsInGlobalReplicationGroupError&gt;&gt; DecreaseNodeGroupsInGlobalReplicationGroupAsResult(DecreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DecreaseReplicaCount(DecreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Dynamically decreases the number of replicas in a Valkey or Redis OSS (cluster mode disabled) replication group or the number of replica nodes in one or more node groups (shards) of a Valkey or Redis OSS (cluster mode enabled) replication group. This operation is performed with no cluster down time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DecreaseReplicaCount(new DecreaseReplicaCountRequest
    {
        Body = new ActionDecreaseReplicaCountRequest
        {
            ReplicationGroupId = "some example string",
            ApplyImmediately = true,
        },
    });
}
catch (ApiException<DecreaseReplicaCountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DecreaseReplicaCountAsResult(new DecreaseReplicaCountRequest
{
    Body = new ActionDecreaseReplicaCountRequest
    {
        ReplicationGroupId = "some example string",
        ApplyImmediately = true,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DecreaseReplicaCountRequest](src/AmazonElasticache/Requests/Operations/DecreaseReplicaCountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DecreaseReplicaCountError](src/AmazonElasticache/Errors/DecreaseReplicaCountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DecreaseReplicaCountError&gt;&gt; DecreaseReplicaCountAsResult(DecreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteReplicationGroup(DeleteReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing replication group. By default, this operation deletes the entire replication group, including the primary/primaries and all of the read replicas. If the replication group has only one primary, you can optionally delete only the read replicas, while retaining the primary by setting RetainPrimaryCluster=true. When you receive a successful response from this operation, Amazon ElastiCache immediately begins deleting the selected resources; you cannot cancel or revert this operation. CreateSnapshot permission is required to create a final snapshot. Without this permission, the API call will fail with an Access Denied exception. This operation is valid for Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteReplicationGroup(new DeleteReplicationGroupRequest
    {
        Body = new ActionDeleteReplicationGroupRequest { ReplicationGroupId = "some example string" },
    });
}
catch (ApiException<DeleteReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DeleteReplicationGroupAsResult(new DeleteReplicationGroupRequest
{
    Body = new ActionDeleteReplicationGroupRequest { ReplicationGroupId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteReplicationGroupRequest](src/AmazonElasticache/Requests/Operations/DeleteReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteReplicationGroupError](src/AmazonElasticache/Errors/DeleteReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteReplicationGroupError&gt;&gt; DeleteReplicationGroupAsResult(DeleteReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCacheEngineVersions(DescribeCacheEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of the available cache engines and their versions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeCacheEngineVersions(new DescribeCacheEngineVersionsRequest
    {
        Body = new ActionDescribeCacheEngineVersionsRequest(),
    });
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeCacheEngineVersionsAsResult(new DescribeCacheEngineVersionsRequest
{
    Body = new ActionDescribeCacheEngineVersionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    // TODO: Handle 'error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCacheEngineVersionsRequest](src/AmazonElasticache/Requests/Operations/DescribeCacheEngineVersionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[RawError](src/AmazonElasticache/Core/ErrorResponse/RawError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RawError&gt;&gt; DescribeCacheEngineVersionsAsResult(DescribeCacheEngineVersionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCacheParameters(DescribeCacheParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the detailed parameter list for a particular cache parameter group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeCacheParameters(new DescribeCacheParametersRequest
    {
        Body = new ActionDescribeCacheParametersRequest { CacheParameterGroupName = "some example string" },
    });
}
catch (ApiException<DescribeCacheParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeCacheParametersAsResult(new DescribeCacheParametersRequest
{
    Body = new ActionDescribeCacheParametersRequest { CacheParameterGroupName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCacheParametersRequest](src/AmazonElasticache/Requests/Operations/DescribeCacheParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeCacheParametersError](src/AmazonElasticache/Errors/DescribeCacheParametersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeCacheParametersError&gt;&gt; DescribeCacheParametersAsResult(DescribeCacheParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEngineDefaultParameters(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the default engine and system parameter information for the specified cache engine.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEngineDefaultParameters(new DescribeEngineDefaultParametersRequest
    {
        Body = new ActionDescribeEngineDefaultParametersRequest { CacheParameterGroupFamily = "some example string" },
    });
}
catch (ApiException<DescribeEngineDefaultParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEngineDefaultParametersAsResult(new DescribeEngineDefaultParametersRequest
{
    Body = new ActionDescribeEngineDefaultParametersRequest { CacheParameterGroupFamily = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEngineDefaultParametersRequest](src/AmazonElasticache/Requests/Operations/DescribeEngineDefaultParametersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeEngineDefaultParametersError](src/AmazonElasticache/Errors/DescribeEngineDefaultParametersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEngineDefaultParametersError&gt;&gt; DescribeEngineDefaultParametersAsResult(DescribeEngineDefaultParametersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEvents(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns events related to clusters, cache security groups, and cache parameter groups. You can obtain events specific to a particular cluster, cache security group, or cache parameter group by providing the name as a parameter. By default, only the events occurring within the last hour are returned; however, you can retrieve up to 14 days' worth of events if necessary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeEvents(new DescribeEventsRequest { Body = new ActionDescribeEventsRequest() });
}
catch (ApiException<DescribeEventsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeEventsAsResult(new DescribeEventsRequest
{
    Body = new ActionDescribeEventsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEventsRequest](src/AmazonElasticache/Requests/Operations/DescribeEventsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeEventsError](src/AmazonElasticache/Errors/DescribeEventsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeEventsError&gt;&gt; DescribeEventsAsResult(DescribeEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReservedCacheNodes(DescribeReservedCacheNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about reserved cache nodes for this account, or about a specified reserved cache node.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeReservedCacheNodes(new DescribeReservedCacheNodesRequest
    {
        Body = new ActionDescribeReservedCacheNodesRequest(),
    });
}
catch (ApiException<DescribeReservedCacheNodesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeReservedCacheNodesAsResult(new DescribeReservedCacheNodesRequest
{
    Body = new ActionDescribeReservedCacheNodesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReservedCacheNodesRequest](src/AmazonElasticache/Requests/Operations/DescribeReservedCacheNodesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeReservedCacheNodesError](src/AmazonElasticache/Errors/DescribeReservedCacheNodesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReservedCacheNodesError&gt;&gt; DescribeReservedCacheNodesAsResult(DescribeReservedCacheNodesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeReservedCacheNodesOfferings(DescribeReservedCacheNodesOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists available reserved cache node offerings.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeReservedCacheNodesOfferings(new DescribeReservedCacheNodesOfferingsRequest
    {
        Body = new ActionDescribeReservedCacheNodesOfferingsRequest(),
    });
}
catch (ApiException<DescribeReservedCacheNodesOfferingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeReservedCacheNodesOfferingsAsResult(
    new DescribeReservedCacheNodesOfferingsRequest { Body = new ActionDescribeReservedCacheNodesOfferingsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeReservedCacheNodesOfferingsRequest](src/AmazonElasticache/Requests/Operations/DescribeReservedCacheNodesOfferingsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeReservedCacheNodesOfferingsError](src/AmazonElasticache/Errors/DescribeReservedCacheNodesOfferingsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeReservedCacheNodesOfferingsError&gt;&gt; DescribeReservedCacheNodesOfferingsAsResult(DescribeReservedCacheNodesOfferingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServiceUpdates(DescribeServiceUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details of the service updates

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeServiceUpdates(new DescribeServiceUpdatesRequest
    {
        Body = new ActionDescribeServiceUpdatesRequest(),
    });
}
catch (ApiException<DescribeServiceUpdatesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.DescribeServiceUpdatesAsResult(new DescribeServiceUpdatesRequest
{
    Body = new ActionDescribeServiceUpdatesRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServiceUpdatesRequest](src/AmazonElasticache/Requests/Operations/DescribeServiceUpdatesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeServiceUpdatesError](src/AmazonElasticache/Errors/DescribeServiceUpdatesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServiceUpdatesError&gt;&gt; DescribeServiceUpdatesAsResult(DescribeServiceUpdatesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task FailoverGlobalReplicationGroup(FailoverGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Used to failover the primary region to a secondary region. The secondary region will become primary, and all other clusters will become secondary.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.FailoverGlobalReplicationGroup(new FailoverGlobalReplicationGroupRequest
    {
        Body = new ActionFailoverGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            PrimaryRegion = "some example string",
            PrimaryReplicationGroupId = "some example string",
        },
    });
}
catch (ApiException<FailoverGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.FailoverGlobalReplicationGroupAsResult(new FailoverGlobalReplicationGroupRequest
{
    Body = new ActionFailoverGlobalReplicationGroupRequest
    {
        GlobalReplicationGroupId = "some example string",
        PrimaryRegion = "some example string",
        PrimaryReplicationGroupId = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[FailoverGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/Operations/FailoverGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[FailoverGlobalReplicationGroupError](src/AmazonElasticache/Errors/FailoverGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, FailoverGlobalReplicationGroupError&gt;&gt; FailoverGlobalReplicationGroupAsResult(FailoverGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IncreaseNodeGroupsInGlobalReplicationGroup(IncreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Increase the number of node groups in the Global datastore

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.IncreaseNodeGroupsInGlobalReplicationGroup(
        new IncreaseNodeGroupsInGlobalReplicationGroupRequest
        {
            Body = new ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest
            {
                GlobalReplicationGroupId = "some example string",
                NodeGroupCount = 1,
                ApplyImmediately = true,
            },
        });
}
catch (ApiException<IncreaseNodeGroupsInGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.IncreaseNodeGroupsInGlobalReplicationGroupAsResult(
    new IncreaseNodeGroupsInGlobalReplicationGroupRequest
    {
        Body = new ActionIncreaseNodeGroupsInGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            NodeGroupCount = 1,
            ApplyImmediately = true,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IncreaseNodeGroupsInGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/Operations/IncreaseNodeGroupsInGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[IncreaseNodeGroupsInGlobalReplicationGroupError](src/AmazonElasticache/Errors/IncreaseNodeGroupsInGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, IncreaseNodeGroupsInGlobalReplicationGroupError&gt;&gt; IncreaseNodeGroupsInGlobalReplicationGroupAsResult(IncreaseNodeGroupsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IncreaseReplicaCount(IncreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Dynamically increases the number of replicas in a Valkey or Redis OSS (cluster mode disabled) replication group or the number of replica nodes in one or more node groups (shards) of a Valkey or Redis OSS (cluster mode enabled) replication group. This operation is performed with no cluster down time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.IncreaseReplicaCount(new IncreaseReplicaCountRequest
    {
        Body = new ActionIncreaseReplicaCountRequest
        {
            ReplicationGroupId = "some example string",
            ApplyImmediately = true,
        },
    });
}
catch (ApiException<IncreaseReplicaCountError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.IncreaseReplicaCountAsResult(new IncreaseReplicaCountRequest
{
    Body = new ActionIncreaseReplicaCountRequest
    {
        ReplicationGroupId = "some example string",
        ApplyImmediately = true,
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IncreaseReplicaCountRequest](src/AmazonElasticache/Requests/Operations/IncreaseReplicaCountRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[IncreaseReplicaCountError](src/AmazonElasticache/Errors/IncreaseReplicaCountError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, IncreaseReplicaCountError&gt;&gt; IncreaseReplicaCountAsResult(IncreaseReplicaCountRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAllowedNodeTypeModifications(ListAllowedNodeTypeModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all available node types that you can scale with your cluster's replication group's current node type. When you use the ModifyCacheCluster or ModifyReplicationGroup operations to scale your cluster or replication group, the value of the CacheNodeType parameter must be one of the node types returned by this operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListAllowedNodeTypeModifications(new ListAllowedNodeTypeModificationsRequest
    {
        Body = new ActionListAllowedNodeTypeModificationsRequest(),
    });
}
catch (ApiException<ListAllowedNodeTypeModificationsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ListAllowedNodeTypeModificationsAsResult(
    new ListAllowedNodeTypeModificationsRequest { Body = new ActionListAllowedNodeTypeModificationsRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAllowedNodeTypeModificationsRequest](src/AmazonElasticache/Requests/Operations/ListAllowedNodeTypeModificationsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ListAllowedNodeTypeModificationsError](src/AmazonElasticache/Errors/ListAllowedNodeTypeModificationsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListAllowedNodeTypeModificationsError&gt;&gt; ListAllowedNodeTypeModificationsAsResult(ListAllowedNodeTypeModificationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyCacheCluster(ModifyCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings for a cluster. You can use this operation to change one or more cluster configuration parameters by specifying the parameters and the new values.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyCacheCluster(new ModifyCacheClusterRequest
    {
        Body = new ActionModifyCacheClusterRequest { CacheClusterId = "some example string" },
    });
}
catch (ApiException<ModifyCacheClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyCacheClusterAsResult(new ModifyCacheClusterRequest
{
    Body = new ActionModifyCacheClusterRequest { CacheClusterId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyCacheClusterRequest](src/AmazonElasticache/Requests/Operations/ModifyCacheClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyCacheClusterError](src/AmazonElasticache/Errors/ModifyCacheClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyCacheClusterError&gt;&gt; ModifyCacheClusterAsResult(ModifyCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationGroup(ModifyReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies the settings for a replication group. This is limited to Valkey and Redis OSS 7 and above. Scaling for Valkey or Redis OSS (cluster mode enabled) in the ElastiCache User Guide ModifyReplicationGroupShardConfiguration in the ElastiCache API Reference This operation is valid for Valkey or Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyReplicationGroup(new ModifyReplicationGroupRequest
    {
        Body = new ActionModifyReplicationGroupRequest { ReplicationGroupId = "some example string" },
    });
}
catch (ApiException<ModifyReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyReplicationGroupAsResult(new ModifyReplicationGroupRequest
{
    Body = new ActionModifyReplicationGroupRequest { ReplicationGroupId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationGroupRequest](src/AmazonElasticache/Requests/Operations/ModifyReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationGroupError](src/AmazonElasticache/Errors/ModifyReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationGroupError&gt;&gt; ModifyReplicationGroupAsResult(ModifyReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyReplicationGroupShardConfiguration(ModifyReplicationGroupShardConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Modifies a replication group's shards (node groups) by allowing you to add shards, remove shards, or rebalance the keyspaces among existing shards.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ModifyReplicationGroupShardConfiguration(new ModifyReplicationGroupShardConfigurationRequest
    {
        Body = new ActionModifyReplicationGroupShardConfigurationRequest
        {
            ReplicationGroupId = "some example string",
            NodeGroupCount = 1,
            ApplyImmediately = true,
        },
    });
}
catch (ApiException<ModifyReplicationGroupShardConfigurationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.ModifyReplicationGroupShardConfigurationAsResult(
    new ModifyReplicationGroupShardConfigurationRequest
    {
        Body = new ActionModifyReplicationGroupShardConfigurationRequest
        {
            ReplicationGroupId = "some example string",
            NodeGroupCount = 1,
            ApplyImmediately = true,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyReplicationGroupShardConfigurationRequest](src/AmazonElasticache/Requests/Operations/ModifyReplicationGroupShardConfigurationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyReplicationGroupShardConfigurationError](src/AmazonElasticache/Errors/ModifyReplicationGroupShardConfigurationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyReplicationGroupShardConfigurationError&gt;&gt; ModifyReplicationGroupShardConfigurationAsResult(ModifyReplicationGroupShardConfigurationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PrepareMigration(PrepareMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Prepares the serverless cache for data migration by validating the configuration and setting up the migration resources.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PrepareMigration(new PrepareMigrationOperationRequest
    {
        Body = new ActionPrepareMigrationRequest
        {
            ServerlessCacheName = "some example string",
            CustomerNodeEndpointList = [new CustomerNodeEndpoint()],
        },
    });
}
catch (ApiException<PrepareMigrationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PrepareMigrationAsResult(new PrepareMigrationOperationRequest
{
    Body = new ActionPrepareMigrationRequest
    {
        ServerlessCacheName = "some example string",
        CustomerNodeEndpointList = [new CustomerNodeEndpoint()],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PrepareMigrationOperationRequest](src/AmazonElasticache/Requests/Operations/PrepareMigrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[PrepareMigrationError](src/AmazonElasticache/Errors/PrepareMigrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PrepareMigrationError&gt;&gt; PrepareMigrationAsResult(PrepareMigrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task PurchaseReservedCacheNodesOffering(PurchaseReservedCacheNodesOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Allows you to purchase a reserved cache node offering. Reserved nodes are not eligible for cancellation and are non-refundable. For more information, see Managing Costs with Reserved Nodes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.PurchaseReservedCacheNodesOffering(new PurchaseReservedCacheNodesOfferingRequest
    {
        Body = new ActionPurchaseReservedCacheNodesOfferingRequest
        {
            ReservedCacheNodesOfferingId = "some example string",
        },
    });
}
catch (ApiException<PurchaseReservedCacheNodesOfferingError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.PurchaseReservedCacheNodesOfferingAsResult(
    new PurchaseReservedCacheNodesOfferingRequest
    {
        Body = new ActionPurchaseReservedCacheNodesOfferingRequest
        {
            ReservedCacheNodesOfferingId = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[PurchaseReservedCacheNodesOfferingRequest](src/AmazonElasticache/Requests/Operations/PurchaseReservedCacheNodesOfferingRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[PurchaseReservedCacheNodesOfferingError](src/AmazonElasticache/Errors/PurchaseReservedCacheNodesOfferingError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, PurchaseReservedCacheNodesOfferingError&gt;&gt; PurchaseReservedCacheNodesOfferingAsResult(PurchaseReservedCacheNodesOfferingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebalanceSlotsInGlobalReplicationGroup(RebalanceSlotsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Redistribute slots to ensure uniform distribution across existing shards in the cluster.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RebalanceSlotsInGlobalReplicationGroup(new RebalanceSlotsInGlobalReplicationGroupRequest
    {
        Body = new ActionRebalanceSlotsInGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            ApplyImmediately = true,
        },
    });
}
catch (ApiException<RebalanceSlotsInGlobalReplicationGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RebalanceSlotsInGlobalReplicationGroupAsResult(
    new RebalanceSlotsInGlobalReplicationGroupRequest
    {
        Body = new ActionRebalanceSlotsInGlobalReplicationGroupRequest
        {
            GlobalReplicationGroupId = "some example string",
            ApplyImmediately = true,
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebalanceSlotsInGlobalReplicationGroupRequest](src/AmazonElasticache/Requests/Operations/RebalanceSlotsInGlobalReplicationGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[RebalanceSlotsInGlobalReplicationGroupError](src/AmazonElasticache/Errors/RebalanceSlotsInGlobalReplicationGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RebalanceSlotsInGlobalReplicationGroupError&gt;&gt; RebalanceSlotsInGlobalReplicationGroupAsResult(RebalanceSlotsInGlobalReplicationGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RebootCacheCluster(RebootCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Reboots some, or all, of the cache nodes within a provisioned cluster. This operation applies any modified cache parameter groups to the cluster. The reboot operation takes place as soon as possible, and results in a momentary outage to the cluster. During the reboot, the cluster status is set to REBOOTING. The reboot causes the contents of the cache (for each cache node being rebooted) to be lost. When the reboot is complete, a cluster event is created. Rebooting a cluster is currently supported on Memcached, Valkey and Redis OSS (cluster mode disabled) clusters. Rebooting is not supported on Valkey or Redis OSS (cluster mode enabled) clusters. If you make changes to parameters that require a Valkey or Redis OSS (cluster mode enabled) cluster reboot for the changes to be applied, see Rebooting a Cluster for an alternate process.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RebootCacheCluster(new RebootCacheClusterRequest
    {
        Body = new ActionRebootCacheClusterRequest
        {
            CacheClusterId = "some example string",
            CacheNodeIdsToReboot = ["some example string"],
        },
    });
}
catch (ApiException<RebootCacheClusterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RebootCacheClusterAsResult(new RebootCacheClusterRequest
{
    Body = new ActionRebootCacheClusterRequest
    {
        CacheClusterId = "some example string",
        CacheNodeIdsToReboot = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RebootCacheClusterRequest](src/AmazonElasticache/Requests/Operations/RebootCacheClusterRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[RebootCacheClusterError](src/AmazonElasticache/Errors/RebootCacheClusterError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RebootCacheClusterError&gt;&gt; RebootCacheClusterAsResult(RebootCacheClusterRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RevokeCacheSecurityGroupIngress(RevokeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Revokes ingress from a cache security group. Use this operation to disallow access from an Amazon EC2 security group that had been previously authorized.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.RevokeCacheSecurityGroupIngress(new RevokeCacheSecurityGroupIngressRequest
    {
        Body = new ActionRevokeCacheSecurityGroupIngressRequest
        {
            CacheSecurityGroupName = "some example string",
            Ec2SecurityGroupName = "some example string",
            Ec2SecurityGroupOwnerId = "some example string",
        },
    });
}
catch (ApiException<RevokeCacheSecurityGroupIngressError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.RevokeCacheSecurityGroupIngressAsResult(new RevokeCacheSecurityGroupIngressRequest
{
    Body = new ActionRevokeCacheSecurityGroupIngressRequest
    {
        CacheSecurityGroupName = "some example string",
        Ec2SecurityGroupName = "some example string",
        Ec2SecurityGroupOwnerId = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RevokeCacheSecurityGroupIngressRequest](src/AmazonElasticache/Requests/Operations/RevokeCacheSecurityGroupIngressRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[RevokeCacheSecurityGroupIngressError](src/AmazonElasticache/Errors/RevokeCacheSecurityGroupIngressError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RevokeCacheSecurityGroupIngressError&gt;&gt; RevokeCacheSecurityGroupIngressAsResult(RevokeCacheSecurityGroupIngressRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TestFailover(TestFailoverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Represents the input of a TestFailover operation which tests automatic failover on a specified node group (called shard in the console) in a replication group (called cluster in the console). This API is designed for testing the behavior of your application in case of ElastiCache failover. It is not designed to be an operational tool for initiating a failover to overcome a problem you may have with the cluster. Moreover, in certain conditions such as large-scale operational events, Amazon may block this API. Note the following A customer can use this operation to test automatic failover on up to 15 shards (called node groups in the ElastiCache API and Amazon CLI) in any rolling 24-hour period. If calling this operation on shards in different clusters (called replication groups in the API and CLI), the calls can be made concurrently. If calling this operation multiple times on different shards in the same Valkey or Redis OSS (cluster mode enabled) replication group, the first node replacement must complete before a subsequent call can be made. To determine whether the node replacement is complete you can check Events using the Amazon ElastiCache console, the Amazon CLI, or the Elast

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.TestFailover(new TestFailoverRequest
    {
        Body = new ActionTestFailoverRequest
        {
            ReplicationGroupId = "some example string",
            NodeGroupId = "some example string",
        },
    });
}
catch (ApiException<TestFailoverError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Operations.TestFailoverAsResult(new TestFailoverRequest
{
    Body = new ActionTestFailoverRequest
    {
        ReplicationGroupId = "some example string",
        NodeGroupId = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TestFailoverRequest](src/AmazonElasticache/Requests/Operations/TestFailoverRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[TestFailoverError](src/AmazonElasticache/Errors/TestFailoverError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, TestFailoverError&gt;&gt; TestFailoverAsResult(TestFailoverRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServerlessCacheApi

> Source: [ServerlessCacheApi](src/AmazonElasticache/Api/ServerlessCacheApi.cs)

<details>
<summary><code>Task CreateServerlessCache(CreateServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a serverless cache.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheApi.CreateServerlessCache(new CreateServerlessCacheOperationRequest
    {
        Body = new ActionCreateServerlessCacheRequest
        {
            ServerlessCacheName = "some example string",
            Engine = "some example string",
        },
    });
}
catch (ApiException<CreateServerlessCacheError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheApi.CreateServerlessCacheAsResult(new CreateServerlessCacheOperationRequest
{
    Body = new ActionCreateServerlessCacheRequest
    {
        ServerlessCacheName = "some example string",
        Engine = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServerlessCacheOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheApi/CreateServerlessCacheOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateServerlessCacheError](src/AmazonElasticache/Errors/CreateServerlessCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateServerlessCacheError&gt;&gt; CreateServerlessCacheAsResult(CreateServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteServerlessCache(DeleteServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a specified existing serverless cache. CreateServerlessCacheSnapshot permission is required to create a final snapshot. Without this permission, the API call will fail with an Access Denied exception.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheApi.DeleteServerlessCache(new DeleteServerlessCacheOperationRequest
    {
        Body = new ActionDeleteServerlessCacheRequest { ServerlessCacheName = "some example string" },
    });
}
catch (ApiException<DeleteServerlessCacheError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheApi.DeleteServerlessCacheAsResult(new DeleteServerlessCacheOperationRequest
{
    Body = new ActionDeleteServerlessCacheRequest { ServerlessCacheName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServerlessCacheOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheApi/DeleteServerlessCacheOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteServerlessCacheError](src/AmazonElasticache/Errors/DeleteServerlessCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteServerlessCacheError&gt;&gt; DeleteServerlessCacheAsResult(DeleteServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServerlessCaches(DescribeServerlessCachesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about a specific serverless cache. If no identifier is specified, then the API returns information on all the serverless caches belonging to this Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheApi.DescribeServerlessCaches(new DescribeServerlessCachesOperationRequest
    {
        Body = new ActionDescribeServerlessCachesRequest(),
    });
}
catch (ApiException<DescribeServerlessCachesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheApi.DescribeServerlessCachesAsResult(
    new DescribeServerlessCachesOperationRequest { Body = new ActionDescribeServerlessCachesRequest() });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServerlessCachesOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheApi/DescribeServerlessCachesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeServerlessCachesError](src/AmazonElasticache/Errors/DescribeServerlessCachesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServerlessCachesError&gt;&gt; DescribeServerlessCachesAsResult(DescribeServerlessCachesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyServerlessCache(ModifyServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API modifies the attributes of a serverless cache.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheApi.ModifyServerlessCache(new ModifyServerlessCacheOperationRequest
    {
        Body = new ActionModifyServerlessCacheRequest { ServerlessCacheName = "some example string" },
    });
}
catch (ApiException<ModifyServerlessCacheError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheApi.ModifyServerlessCacheAsResult(new ModifyServerlessCacheOperationRequest
{
    Body = new ActionModifyServerlessCacheRequest { ServerlessCacheName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyServerlessCacheOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheApi/ModifyServerlessCacheOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyServerlessCacheError](src/AmazonElasticache/Errors/ModifyServerlessCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyServerlessCacheError&gt;&gt; ModifyServerlessCacheAsResult(ModifyServerlessCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## ServerlessCacheSnapshotApi

> Source: [ServerlessCacheSnapshotApi](src/AmazonElasticache/Api/ServerlessCacheSnapshotApi.cs)

<details>
<summary><code>Task CreateServerlessCacheSnapshot(CreateServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

This API creates a copy of an entire ServerlessCache at a specific moment in time. Available for Valkey, Redis OSS and Serverless Memcached only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheSnapshotApi.CreateServerlessCacheSnapshot(
        new CreateServerlessCacheSnapshotOperationRequest
        {
            Body = new ActionCreateServerlessCacheSnapshotRequest
            {
                ServerlessCacheSnapshotName = "some example string",
                ServerlessCacheName = "some example string",
            },
        });
}
catch (ApiException<CreateServerlessCacheSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheSnapshotApi.CreateServerlessCacheSnapshotAsResult(
    new CreateServerlessCacheSnapshotOperationRequest
    {
        Body = new ActionCreateServerlessCacheSnapshotRequest
        {
            ServerlessCacheSnapshotName = "some example string",
            ServerlessCacheName = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateServerlessCacheSnapshotOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/CreateServerlessCacheSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateServerlessCacheSnapshotError](src/AmazonElasticache/Errors/CreateServerlessCacheSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateServerlessCacheSnapshotError&gt;&gt; CreateServerlessCacheSnapshotAsResult(CreateServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteServerlessCacheSnapshot(DeleteServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing serverless cache snapshot. Available for Valkey, Redis OSS and Serverless Memcached only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheSnapshotApi.DeleteServerlessCacheSnapshot(
        new DeleteServerlessCacheSnapshotOperationRequest
        {
            Body = new ActionDeleteServerlessCacheSnapshotRequest
            {
                ServerlessCacheSnapshotName = "some example string",
            },
        });
}
catch (ApiException<DeleteServerlessCacheSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheSnapshotApi.DeleteServerlessCacheSnapshotAsResult(
    new DeleteServerlessCacheSnapshotOperationRequest
    {
        Body = new ActionDeleteServerlessCacheSnapshotRequest { ServerlessCacheSnapshotName = "some example string" },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteServerlessCacheSnapshotOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/DeleteServerlessCacheSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteServerlessCacheSnapshotError](src/AmazonElasticache/Errors/DeleteServerlessCacheSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteServerlessCacheSnapshotError&gt;&gt; DeleteServerlessCacheSnapshotAsResult(DeleteServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServerlessCacheSnapshots(DescribeServerlessCacheSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about serverless cache snapshots. By default, this API lists all of the customer’s serverless cache snapshots. It can also describe a single serverless cache snapshot, or the snapshots associated with a particular serverless cache. Available for Valkey, Redis OSS and Serverless Memcached only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheSnapshotApi.DescribeServerlessCacheSnapshots(
        new DescribeServerlessCacheSnapshotsOperationRequest
        {
            Body = new ActionDescribeServerlessCacheSnapshotsRequest(),
        });
}
catch (ApiException<DescribeServerlessCacheSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheSnapshotApi.DescribeServerlessCacheSnapshotsAsResult(
    new DescribeServerlessCacheSnapshotsOperationRequest
    {
        Body = new ActionDescribeServerlessCacheSnapshotsRequest(),
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServerlessCacheSnapshotsOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/DescribeServerlessCacheSnapshotsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeServerlessCacheSnapshotsError](src/AmazonElasticache/Errors/DescribeServerlessCacheSnapshotsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeServerlessCacheSnapshotsError&gt;&gt; DescribeServerlessCacheSnapshotsAsResult(DescribeServerlessCacheSnapshotsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ExportServerlessCacheSnapshot(ExportServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides the functionality to export the serverless cache snapshot data to Amazon S3. Available for Valkey and Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.ServerlessCacheSnapshotApi.ExportServerlessCacheSnapshot(
        new ExportServerlessCacheSnapshotOperationRequest
        {
            Body = new ActionExportServerlessCacheSnapshotRequest
            {
                ServerlessCacheSnapshotName = "some example string",
                S3BucketName = "some example string",
            },
        });
}
catch (ApiException<ExportServerlessCacheSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.ServerlessCacheSnapshotApi.ExportServerlessCacheSnapshotAsResult(
    new ExportServerlessCacheSnapshotOperationRequest
    {
        Body = new ActionExportServerlessCacheSnapshotRequest
        {
            ServerlessCacheSnapshotName = "some example string",
            S3BucketName = "some example string",
        },
    });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ExportServerlessCacheSnapshotOperationRequest](src/AmazonElasticache/Requests/ServerlessCacheSnapshotApi/ExportServerlessCacheSnapshotOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ExportServerlessCacheSnapshotError](src/AmazonElasticache/Errors/ExportServerlessCacheSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ExportServerlessCacheSnapshotError&gt;&gt; ExportServerlessCacheSnapshotAsResult(ExportServerlessCacheSnapshotOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## SnapshotApi

> Source: [SnapshotApi](src/AmazonElasticache/Api/SnapshotApi.cs)

<details>
<summary><code>Task CreateSnapshot(CreateSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a copy of an entire cluster or replication group at a specific moment in time. This operation is valid for Valkey or Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SnapshotApi.CreateSnapshot(new CreateSnapshotRequest
    {
        Body = new ActionCreateSnapshotRequest { SnapshotName = "some example string" },
    });
}
catch (ApiException<CreateSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SnapshotApi.CreateSnapshotAsResult(new CreateSnapshotRequest
{
    Body = new ActionCreateSnapshotRequest { SnapshotName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateSnapshotRequest](src/AmazonElasticache/Requests/SnapshotApi/CreateSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateSnapshotError](src/AmazonElasticache/Errors/CreateSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateSnapshotError&gt;&gt; CreateSnapshotAsResult(CreateSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSnapshot(DeleteSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an existing snapshot. When you receive a successful response from this operation, ElastiCache immediately begins deleting the snapshot; you cannot cancel or revert this operation. This operation is valid for Valkey or Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SnapshotApi.DeleteSnapshot(new DeleteSnapshotRequest
    {
        Body = new ActionDeleteSnapshotRequest { SnapshotName = "some example string" },
    });
}
catch (ApiException<DeleteSnapshotError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SnapshotApi.DeleteSnapshotAsResult(new DeleteSnapshotRequest
{
    Body = new ActionDeleteSnapshotRequest { SnapshotName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSnapshotRequest](src/AmazonElasticache/Requests/SnapshotApi/DeleteSnapshotRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteSnapshotError](src/AmazonElasticache/Errors/DeleteSnapshotError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteSnapshotError&gt;&gt; DeleteSnapshotAsResult(DeleteSnapshotRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSnapshots(DescribeSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns information about cluster or replication group snapshots. By default, DescribeSnapshots lists all of your snapshots; it can optionally describe a single snapshot, or just the snapshots associated with a particular cache cluster. This operation is valid for Valkey or Redis OSS only.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.SnapshotApi.DescribeSnapshots(new DescribeSnapshotsRequest
    {
        Body = new ActionDescribeSnapshotsRequest(),
    });
}
catch (ApiException<DescribeSnapshotsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.SnapshotApi.DescribeSnapshotsAsResult(new DescribeSnapshotsRequest
{
    Body = new ActionDescribeSnapshotsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSnapshotsRequest](src/AmazonElasticache/Requests/SnapshotApi/DescribeSnapshotsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeSnapshotsError](src/AmazonElasticache/Errors/DescribeSnapshotsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeSnapshotsError&gt;&gt; DescribeSnapshotsAsResult(DescribeSnapshotsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## TagApi

> Source: [TagApi](src/AmazonElasticache/Api/TagApi.cs)

<details>
<summary><code>Task AddTagsToResource(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

A tag is a key-value pair where the key and value are case-sensitive. You can use tags to categorize and track all your ElastiCache resources. When you add or remove tags on replication groups, those actions will be replicated to all nodes in the replication group. For more information, see Resource-level permissions. For example, you can use cost-allocation tags to your ElastiCache resources, Amazon generates a cost allocation report as a comma-separated value (CSV) file with your usage and costs aggregated by your tags. You can apply tags that represent business categories (such as cost centers, application names, or owners) to organize your costs across multiple services. For more information, see Using Cost Allocation Tags in Amazon ElastiCache in the ElastiCache User Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.AddTagsToResource(new AddTagsToResourceRequest
    {
        Body = new ActionAddTagsToResourceRequest { ResourceName = "some example string", Tags = [new Tag()] },
    });
}
catch (ApiException<AddTagsToResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.AddTagsToResourceAsResult(new AddTagsToResourceRequest
{
    Body = new ActionAddTagsToResourceRequest { ResourceName = "some example string", Tags = [new Tag()] },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddTagsToResourceRequest](src/AmazonElasticache/Requests/TagApi/AddTagsToResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[AddTagsToResourceError](src/AmazonElasticache/Errors/AddTagsToResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, AddTagsToResourceError&gt;&gt; AddTagsToResourceAsResult(AddTagsToResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all tags currently on a named resource. A tag is a key-value pair where the key and value are case-sensitive. You can use tags to categorize and track all your ElastiCache resources. When you add or remove tags on replication groups, those actions will be replicated to all nodes in the replication group. For more information, see Resource-level permissions. If the cluster is not in the available state, ListTagsForResource returns an error.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.ListTagsForResource(new ListTagsForResourceRequest
    {
        Body = new ActionListTagsForResourceRequest { ResourceName = "some example string" },
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    Body = new ActionListTagsForResourceRequest { ResourceName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonElasticache/Requests/TagApi/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonElasticache/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveTagsFromResource(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes the tags identified by the TagKeys list from the named resource. A tag is a key-value pair where the key and value are case-sensitive. You can use tags to categorize and track all your ElastiCache resources. When you add or remove tags on replication groups, those actions will be replicated to all nodes in the replication group. For more information, see Resource-level permissions.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.TagApi.RemoveTagsFromResource(new RemoveTagsFromResourceRequest
    {
        Body = new ActionRemoveTagsFromResourceRequest
        {
            ResourceName = "some example string",
            TagKeys = ["some example string"],
        },
    });
}
catch (ApiException<RemoveTagsFromResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.TagApi.RemoveTagsFromResourceAsResult(new RemoveTagsFromResourceRequest
{
    Body = new ActionRemoveTagsFromResourceRequest
    {
        ResourceName = "some example string",
        TagKeys = ["some example string"],
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveTagsFromResourceRequest](src/AmazonElasticache/Requests/TagApi/RemoveTagsFromResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[RemoveTagsFromResourceError](src/AmazonElasticache/Errors/RemoveTagsFromResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, RemoveTagsFromResourceError&gt;&gt; RemoveTagsFromResourceAsResult(RemoveTagsFromResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UpdateActionApi

> Source: [UpdateActionApi](src/AmazonElasticache/Api/UpdateActionApi.cs)

<details>
<summary><code>Task BatchApplyUpdateAction(BatchApplyUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Apply the service update. For more information on service updates and applying them, see Applying Service Updates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UpdateActionApi.BatchApplyUpdateAction(new BatchApplyUpdateActionRequest
    {
        Body = new ActionBatchApplyUpdateActionRequest { ServiceUpdateName = "some example string" },
    });
}
catch (ApiException<BatchApplyUpdateActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UpdateActionApi.BatchApplyUpdateActionAsResult(new BatchApplyUpdateActionRequest
{
    Body = new ActionBatchApplyUpdateActionRequest { ServiceUpdateName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchApplyUpdateActionRequest](src/AmazonElasticache/Requests/UpdateActionApi/BatchApplyUpdateActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[BatchApplyUpdateActionError](src/AmazonElasticache/Errors/BatchApplyUpdateActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchApplyUpdateActionError&gt;&gt; BatchApplyUpdateActionAsResult(BatchApplyUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task BatchStopUpdateAction(BatchStopUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stop the service update. For more information on service updates and stopping them, see Stopping Service Updates.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UpdateActionApi.BatchStopUpdateAction(new BatchStopUpdateActionRequest
    {
        Body = new ActionBatchStopUpdateActionRequest { ServiceUpdateName = "some example string" },
    });
}
catch (ApiException<BatchStopUpdateActionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UpdateActionApi.BatchStopUpdateActionAsResult(new BatchStopUpdateActionRequest
{
    Body = new ActionBatchStopUpdateActionRequest { ServiceUpdateName = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BatchStopUpdateActionRequest](src/AmazonElasticache/Requests/UpdateActionApi/BatchStopUpdateActionRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[BatchStopUpdateActionError](src/AmazonElasticache/Errors/BatchStopUpdateActionError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, BatchStopUpdateActionError&gt;&gt; BatchStopUpdateActionAsResult(BatchStopUpdateActionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUpdateActions(DescribeUpdateActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns details of the update actions

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UpdateActionApi.DescribeUpdateActions(new DescribeUpdateActionsRequest
    {
        Body = new ActionDescribeUpdateActionsRequest(),
    });
}
catch (ApiException<DescribeUpdateActionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UpdateActionApi.DescribeUpdateActionsAsResult(new DescribeUpdateActionsRequest
{
    Body = new ActionDescribeUpdateActionsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUpdateActionsRequest](src/AmazonElasticache/Requests/UpdateActionApi/DescribeUpdateActionsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeUpdateActionsError](src/AmazonElasticache/Errors/DescribeUpdateActionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeUpdateActionsError&gt;&gt; DescribeUpdateActionsAsResult(DescribeUpdateActionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserApi

> Source: [UserApi](src/AmazonElasticache/Api/UserApi.cs)

<details>
<summary><code>Task CreateUser(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For Valkey engine version 7.2 onwards and Redis OSS 6.0 to 7.1: Creates a user. For more information, see Using Role Based Access Control (RBAC).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserApi.CreateUser(new CreateUserRequest
    {
        Body = new ActionCreateUserRequest
        {
            UserId = "some example string",
            UserName = "some example string",
            Engine = "some example string",
            AccessString = "some example string",
        },
    });
}
catch (ApiException<CreateUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserApi.CreateUserAsResult(new CreateUserRequest
{
    Body = new ActionCreateUserRequest
    {
        UserId = "some example string",
        UserName = "some example string",
        Engine = "some example string",
        AccessString = "some example string",
    },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserRequest](src/AmazonElasticache/Requests/UserApi/CreateUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateUserError](src/AmazonElasticache/Errors/CreateUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateUserError&gt;&gt; CreateUserAsResult(CreateUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For Valkey engine version 7.2 onwards and Redis OSS 6.0 onwards: Deletes a user. The user will be removed from all user groups and in turn removed from all replication groups. For more information, see Using Role Based Access Control (RBAC).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserApi.DeleteUser(new DeleteUserRequest
    {
        Body = new ActionDeleteUserRequest { UserId = "some example string" },
    });
}
catch (ApiException<DeleteUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserApi.DeleteUserAsResult(new DeleteUserRequest
{
    Body = new ActionDeleteUserRequest { UserId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserRequest](src/AmazonElasticache/Requests/UserApi/DeleteUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteUserError](src/AmazonElasticache/Errors/DeleteUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteUserError&gt;&gt; DeleteUserAsResult(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUsers(DescribeUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of users.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserApi.DescribeUsers(new DescribeUsersRequest { Body = new ActionDescribeUsersRequest() });
}
catch (ApiException<DescribeUsersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserApi.DescribeUsersAsResult(new DescribeUsersRequest
{
    Body = new ActionDescribeUsersRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUsersRequest](src/AmazonElasticache/Requests/UserApi/DescribeUsersRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeUsersError](src/AmazonElasticache/Errors/DescribeUsersError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeUsersError&gt;&gt; DescribeUsersAsResult(DescribeUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyUser(ModifyUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes user password(s) and/or access string.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserApi.ModifyUser(new ModifyUserRequest
    {
        Body = new ActionModifyUserRequest { UserId = "some example string" },
    });
}
catch (ApiException<ModifyUserError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserApi.ModifyUserAsResult(new ModifyUserRequest
{
    Body = new ActionModifyUserRequest { UserId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyUserRequest](src/AmazonElasticache/Requests/UserApi/ModifyUserRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyUserError](src/AmazonElasticache/Errors/ModifyUserError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyUserError&gt;&gt; ModifyUserAsResult(ModifyUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## UserGroupApi

> Source: [UserGroupApi](src/AmazonElasticache/Api/UserGroupApi.cs)

<details>
<summary><code>Task CreateUserGroup(CreateUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For Valkey engine version 7.2 onwards and Redis OSS 6.0 to 7.1: Creates a user group. For more information, see Using Role Based Access Control (RBAC)

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserGroupApi.CreateUserGroup(new CreateUserGroupRequest
    {
        Body = new ActionCreateUserGroupRequest { UserGroupId = "some example string", Engine = "some example string" },
    });
}
catch (ApiException<CreateUserGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserGroupApi.CreateUserGroupAsResult(new CreateUserGroupRequest
{
    Body = new ActionCreateUserGroupRequest { UserGroupId = "some example string", Engine = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateUserGroupRequest](src/AmazonElasticache/Requests/UserGroupApi/CreateUserGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[CreateUserGroupError](src/AmazonElasticache/Errors/CreateUserGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, CreateUserGroupError&gt;&gt; CreateUserGroupAsResult(CreateUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteUserGroup(DeleteUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

For Valkey engine version 7.2 onwards and Redis OSS 6.0 onwards: Deletes a user group. The user group must first be disassociated from the replication group before it can be deleted. For more information, see Using Role Based Access Control (RBAC).

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserGroupApi.DeleteUserGroup(new DeleteUserGroupRequest
    {
        Body = new ActionDeleteUserGroupRequest { UserGroupId = "some example string" },
    });
}
catch (ApiException<DeleteUserGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserGroupApi.DeleteUserGroupAsResult(new DeleteUserGroupRequest
{
    Body = new ActionDeleteUserGroupRequest { UserGroupId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteUserGroupRequest](src/AmazonElasticache/Requests/UserGroupApi/DeleteUserGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DeleteUserGroupError](src/AmazonElasticache/Errors/DeleteUserGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DeleteUserGroupError&gt;&gt; DeleteUserGroupAsResult(DeleteUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeUserGroups(DescribeUserGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of user groups.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserGroupApi.DescribeUserGroups(new DescribeUserGroupsRequest
    {
        Body = new ActionDescribeUserGroupsRequest(),
    });
}
catch (ApiException<DescribeUserGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserGroupApi.DescribeUserGroupsAsResult(new DescribeUserGroupsRequest
{
    Body = new ActionDescribeUserGroupsRequest(),
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeUserGroupsRequest](src/AmazonElasticache/Requests/UserGroupApi/DescribeUserGroupsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[DescribeUserGroupsError](src/AmazonElasticache/Errors/DescribeUserGroupsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, DescribeUserGroupsError&gt;&gt; DescribeUserGroupsAsResult(DescribeUserGroupsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ModifyUserGroup(ModifyUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Changes the list of users that belong to the user group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.UserGroupApi.ModifyUserGroup(new ModifyUserGroupRequest
    {
        Body = new ActionModifyUserGroupRequest { UserGroupId = "some example string" },
    });
}
catch (ApiException<ModifyUserGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.UserGroupApi.ModifyUserGroupAsResult(new ModifyUserGroupRequest
{
    Body = new ActionModifyUserGroupRequest { UserGroupId = "some example string" },
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetError(out var error))
{
    if (error.TryGetNoContent(out var payload))
    {
        // TODO: Handle 'payload' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ModifyUserGroupRequest](src/AmazonElasticache/Requests/UserGroupApi/ModifyUserGroupRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonElasticache/Core/Exceptions/ApiException.cs)&lt;[ModifyUserGroupError](src/AmazonElasticache/Errors/ModifyUserGroupError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;VoidResponse, ModifyUserGroupError&gt;&gt; ModifyUserGroupAsResult(ModifyUserGroupRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

