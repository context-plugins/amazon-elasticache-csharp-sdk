using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record NodeGroupUpdateStatus
{
    /// <summary>
    /// The ID of the node group
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupId")]
    public string? NodeGroupId { get; init; }

    /// <summary>
    /// The status of the service update on the node group member
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupMemberUpdateStatus")]
    public IReadOnlyList<NodeGroupMemberUpdateStatus>? NodeGroupMemberUpdateStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NodeGroupUpdateStatus? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeGroupId.ValueEquals(other.NodeGroupId)
            && NodeGroupMemberUpdateStatus.ValueEquals(other.NodeGroupMemberUpdateStatus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeGroupId);
        hash.AddValue(NodeGroupMemberUpdateStatus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
