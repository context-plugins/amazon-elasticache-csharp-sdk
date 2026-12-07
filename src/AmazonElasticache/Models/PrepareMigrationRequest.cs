using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Extensions;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record PrepareMigrationRequest
{
    /// <summary>
    /// The name of the serverless cache to prepare for migration.
    /// </summary>
    [JsonPropertyName("ServerlessCacheName")]
    public required string ServerlessCacheName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of endpoints from which to migrate data. For serverless cache migrations, the list should have only one element.
    /// </summary>
    [JsonPropertyName("CustomerNodeEndpointList")]
    public required IReadOnlyList<CustomerNodeEndpoint> CustomerNodeEndpointList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceAuthenticationConfiguration")]
    public SourceAuthenticationConfiguration? SourceAuthenticationConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTlsConfiguration")]
    public SourceTlsConfiguration? SourceTlsConfiguration { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrepareMigrationRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerlessCacheName.ValueEquals(other.ServerlessCacheName)
            && CustomerNodeEndpointList.ValueEquals(other.CustomerNodeEndpointList)
            && SourceAuthenticationConfiguration.ValueEquals(other.SourceAuthenticationConfiguration)
            && SourceTlsConfiguration.ValueEquals(other.SourceTlsConfiguration)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerlessCacheName);
        hash.AddValue(CustomerNodeEndpointList);
        hash.AddValue(SourceAuthenticationConfiguration);
        hash.AddValue(SourceTlsConfiguration);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
