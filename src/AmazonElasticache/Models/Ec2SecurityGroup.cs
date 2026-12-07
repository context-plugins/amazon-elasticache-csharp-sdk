using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record Ec2SecurityGroup
{
    /// <summary>
    /// The status of the Amazon EC2 security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public string? Status { get; init; }

    /// <summary>
    /// The name of the Amazon EC2 security group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2SecurityGroupName")]
    public string? Ec2SecurityGroupName { get; init; }

    /// <summary>
    /// The Amazon account ID of the Amazon EC2 security group owner.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2SecurityGroupOwnerId")]
    public string? Ec2SecurityGroupOwnerId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
