using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record DescribeServerlessCacheSnapshotsResponse
{
    /// <summary>
    /// An optional marker returned from a prior request to support pagination of results from this operation. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by max-results. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NextToken")]
    public string? NextToken { get; init; }

    /// <summary>
    /// The serverless caches snapshots associated with a given description request. Available for Valkey, Redis OSS and Serverless Memcached only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerlessCacheSnapshots")]
    public IReadOnlyList<ServerlessCacheSnapshot>? ServerlessCacheSnapshots { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeServerlessCacheSnapshotsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NextToken.ValueEquals(other.NextToken)
            && ServerlessCacheSnapshots.ValueEquals(other.ServerlessCacheSnapshots)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NextToken);
        hash.AddValue(ServerlessCacheSnapshots);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
