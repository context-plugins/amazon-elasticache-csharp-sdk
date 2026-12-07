using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record UpdateActionResultsMessage
{
    /// <summary>
    /// Update actions that have been processed successfully
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProcessedUpdateActions")]
    public IReadOnlyList<ProcessedUpdateAction>? ProcessedUpdateActions { get; init; }

    /// <summary>
    /// Update actions that haven't been processed successfully
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnprocessedUpdateActions")]
    public IReadOnlyList<UnprocessedUpdateAction>? UnprocessedUpdateActions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateActionResultsMessage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProcessedUpdateActions.ValueEquals(other.ProcessedUpdateActions)
            && UnprocessedUpdateActions.ValueEquals(other.UnprocessedUpdateActions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProcessedUpdateActions);
        hash.AddValue(UnprocessedUpdateActions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
