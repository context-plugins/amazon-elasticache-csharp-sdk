using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record ActionDescribeServiceUpdatesRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "DescribeServiceUpdates";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The unique ID of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateName")]
    public string? ServiceUpdateName { get; init; }

    /// <summary>
    /// The status of the service update
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceUpdateStatus")]
    public IReadOnlyList<ServiceUpdateStatus>? ServiceUpdateStatus { get; init; }

    /// <summary>
    /// The maximum number of records to include in the response
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxRecords")]
    public int? MaxRecords { get; init; }

    /// <summary>
    /// An optional marker returned from a prior request. Use this marker for pagination of results from this operation. If this parameter is specified, the response includes only records beyond the marker, up to the value specified by MaxRecords.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marker")]
    public string? Marker { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeServiceUpdatesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && ServiceUpdateName.ValueEquals(other.ServiceUpdateName)
            && ServiceUpdateStatus.ValueEquals(other.ServiceUpdateStatus)
            && MaxRecords.ValueEquals(other.MaxRecords)
            && Marker.ValueEquals(other.Marker)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(ServiceUpdateName);
        hash.AddValue(ServiceUpdateStatus);
        hash.AddValue(MaxRecords);
        hash.AddValue(Marker);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
