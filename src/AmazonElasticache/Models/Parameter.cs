using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;
using AmazonElasticache.Models.Enums;

namespace AmazonElasticache.Models;

public record Parameter
{
    /// <summary>
    /// The name of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterName")]
    public string? ParameterName { get; init; }

    /// <summary>
    /// The value of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ParameterValue")]
    public string? ParameterValue { get; init; }

    /// <summary>
    /// A description of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The source of the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Source")]
    public string? Source { get; init; }

    /// <summary>
    /// The valid data type for the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DataType")]
    public string? DataType { get; init; }

    /// <summary>
    /// The valid range of values for the parameter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedValues")]
    public string? AllowedValues { get; init; }

    /// <summary>
    /// Indicates whether (true) or not (false) the parameter can be modified. Some parameters have security or operational implications that prevent them from being changed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IsModifiable")]
    public bool? IsModifiable { get; init; }

    /// <summary>
    /// The earliest cache engine version to which the parameter can apply.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MinimumEngineVersion")]
    public string? MinimumEngineVersion { get; init; }

    /// <summary>
    /// Indicates whether a change to the parameter is applied immediately or requires a reboot for the change to be applied. You can force a reboot or wait until the next maintenance window's reboot. For more information, see Rebooting a Cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ChangeType")]
    public ChangeType? ChangeType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
