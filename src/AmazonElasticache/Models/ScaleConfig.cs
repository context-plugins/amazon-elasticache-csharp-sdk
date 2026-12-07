using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ScaleConfig
{
    /// <summary>
    /// The percentage by which to scale the Memcached cluster, either horizontally by adding nodes or vertically by increasing resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScalePercentage")]
    public int? ScalePercentage { get; init; }

    /// <summary>
    /// The time interval in seconds between scaling operations when performing gradual scaling for a Memcached cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ScaleIntervalMinutes")]
    public int? ScaleIntervalMinutes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
