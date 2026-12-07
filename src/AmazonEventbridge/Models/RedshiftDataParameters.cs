using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonEventbridge.Core.Extensions;
using AmazonEventbridge.Core.Models;

namespace AmazonEventbridge.Models;

public record RedshiftDataParameters
{
    /// <summary>
    /// The name or ARN of the secret that enables access to the database. Required when authenticating using Amazon Web Services Secrets Manager.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecretManagerArn")]
    public string? SecretManagerArn { get; init; }

    /// <summary>
    /// The name of the database. Required when authenticating using temporary credentials.
    /// </summary>
    [JsonPropertyName("Database")]
    public required string Database
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The database user name. Required when authenticating using temporary credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DbUser")]
    public string? DbUser { get; init; }

    /// <summary>
    /// The SQL statement text to run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sql")]
    public string? Sql { get; init; }

    /// <summary>
    /// The name of the SQL statement. You can name the SQL statement when you create it to identify the query.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatementName")]
    public string? StatementName { get; init; }

    /// <summary>
    /// Indicates whether to send an event back to EventBridge after the SQL statement runs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WithEvent")]
    public bool? WithEvent { get; init; }

    /// <summary>
    /// One or more SQL statements to run. The SQL statements are run as a single transaction. They run serially in the order of the array. Subsequent SQL statements don't start until the previous statement in the array completes. If any SQL statement fails, then because they are run as one transaction, all work is rolled back.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Sqls")]
    public IReadOnlyList<string>? Sqls { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RedshiftDataParameters? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SecretManagerArn.ValueEquals(other.SecretManagerArn)
            && Database.ValueEquals(other.Database)
            && DbUser.ValueEquals(other.DbUser)
            && Sql.ValueEquals(other.Sql)
            && StatementName.ValueEquals(other.StatementName)
            && WithEvent.ValueEquals(other.WithEvent)
            && Sqls.ValueEquals(other.Sqls)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SecretManagerArn);
        hash.AddValue(Database);
        hash.AddValue(DbUser);
        hash.AddValue(Sql);
        hash.AddValue(StatementName);
        hash.AddValue(WithEvent);
        hash.AddValue(Sqls);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
