using System;
using System.Text.Json.Serialization;
using AmazonElasticache.Core.Models;

namespace AmazonElasticache.Models;

public record ActionRevokeCacheSecurityGroupIngressRequest
{
    [JsonInclude]
    [JsonPropertyName("Action")]
    public string Action { get; private init; } = "RevokeCacheSecurityGroupIngress";

    [JsonInclude]
    [JsonPropertyName("Version")]
    public string Version { get; private init; } = "2015-02-02";

    /// <summary>
    /// The name of the cache security group to revoke ingress from.
    /// </summary>
    [JsonPropertyName("CacheSecurityGroupName")]
    public required string CacheSecurityGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon EC2 security group to revoke access from.
    /// </summary>
    [JsonPropertyName("EC2SecurityGroupName")]
    public required string Ec2SecurityGroupName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon account number of the Amazon EC2 security group owner. Note that this is not the same thing as an Amazon access key ID - you must provide a valid Amazon account number for this parameter.
    /// </summary>
    [JsonPropertyName("EC2SecurityGroupOwnerId")]
    public required string Ec2SecurityGroupOwnerId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
