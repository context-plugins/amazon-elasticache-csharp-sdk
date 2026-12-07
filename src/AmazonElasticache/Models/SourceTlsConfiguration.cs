using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record SourceTlsConfiguration
{
    /// <summary>
    /// The TLS mode to use when connecting to the source. Valid values are none and verify-ca.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTlsMode")]
    public SourceTlsMode? SourceTlsMode { get; init; }

    /// <summary>
    /// The TLS certificate used to verify the identity of the source during migration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceTlsCertificate")]
    public string? SourceTlsCertificate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
