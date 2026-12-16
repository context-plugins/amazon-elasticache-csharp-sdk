using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record DataStorage
{
    /// <summary>
    /// The upper limit for data storage the cache is set to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Maximum")]
    public int? Maximum { get; init; }

    /// <summary>
    /// The lower limit for data storage the cache is set to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Minimum")]
    public int? Minimum { get; init; }

    /// <summary>
    /// The unit that the storage is measured in, in GB.
    /// </summary>
    [JsonInclude]
    [JsonPropertyName("Unit")]
    public string Unit { get; private init; } = "GB";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
