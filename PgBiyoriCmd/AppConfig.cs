using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PgBiyoriCmd;

public class AppConfig
{
    public static string ConfigFilePath =>
        System.IO.Path.ChangeExtension(System.Reflection.Assembly.GetExecutingAssembly().Location, ".conf");
    public static AppConfig Load()
    {
        return JsonSerializer.Deserialize<AppConfig>(System.IO.File.ReadAllText(ConfigFilePath)
        ) ?? throw new InvalidOperationException("Failed to load configuration.");
    }

    [JsonPropertyName("databases")]
    public DbConfig[] DbConfigurations { get; init; }
    public DbConfig? GetDbConfig(string alias)
    {
        if (string.IsNullOrWhiteSpace(alias))
        {
            throw new ArgumentException("Alias cannot be null or empty.", nameof(alias));
        }
        return DbConfigurations.FirstOrDefault(x => x.Alias.Equals(alias, StringComparison.OrdinalIgnoreCase));
    }

    [JsonConstructor]
    public AppConfig(DbConfig[] dbConfigurations)
    {
        DbConfigurations = dbConfigurations ?? throw new ArgumentNullException(nameof(dbConfigurations), "Database configurations cannot be null.");
    }
}
