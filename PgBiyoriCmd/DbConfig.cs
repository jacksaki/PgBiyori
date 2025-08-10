using System.Text.Json.Serialization;

namespace PgBiyoriCmd;

public class DbConfig
{
    [JsonPropertyName("alias")]
    public string Alias { get; init; }
    [JsonPropertyName("display_name")]
    public string DisplayName { get; init; }
    [JsonPropertyName("connection_string")]
    public string ConnectionString { get; init; }
    [JsonPropertyName("schema_name")]
    public string Schema { get; init; }

    [JsonConstructor]
    public DbConfig(string alias, string displayName, string connectionString, string schema)
    {
        Alias = alias;
        DisplayName = displayName;
        ConnectionString = connectionString;
        Schema = schema;
    }
}