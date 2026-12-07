using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record NodeGroup
{
    /// <summary>
    /// The identifier for the node group (shard). A Valkey or Redis OSS (cluster mode disabled) replication group contains only 1 node group; therefore, the node group ID is 0001. A Valkey or Redis OSS (cluster mode enabled) replication group contains 1 to 90 node groups numbered 0001 to 0090. Optionally, the user can provide the id for a node group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupId")]
    public string? NodeGroupId { get; init; }

    /// <summary>
    /// The current state of this replication group - creating, available, modifying, deleting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrimaryEndpoint")]
    public Endpoint? PrimaryEndpoint { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReaderEndpoint")]
    public Endpoint? ReaderEndpoint { get; init; }

    /// <summary>
    /// The keyspace for this node group (shard).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slots")]
    public string? Slots { get; init; }

    /// <summary>
    /// A list containing information about individual nodes within the node group (shard).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NodeGroupMembers")]
    public IReadOnlyList<NodeGroupMember>? NodeGroupMembers { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(NodeGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NodeGroupId.ValueEquals(other.NodeGroupId)
            && Status.ValueEquals(other.Status)
            && PrimaryEndpoint.ValueEquals(other.PrimaryEndpoint)
            && ReaderEndpoint.ValueEquals(other.ReaderEndpoint)
            && Slots.ValueEquals(other.Slots)
            && NodeGroupMembers.ValueEquals(other.NodeGroupMembers)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NodeGroupId);
        hash.AddValue(Status);
        hash.AddValue(PrimaryEndpoint);
        hash.AddValue(ReaderEndpoint);
        hash.AddValue(Slots);
        hash.AddValue(NodeGroupMembers);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
