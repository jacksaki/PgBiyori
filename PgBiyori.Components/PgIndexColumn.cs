using System.Text.Json.Serialization;

namespace PgBiyori.Components;

public class PgIndexColumn
{
    [JsonPropertyName("column_name")]
    public string Name { get; init; }
    [JsonPropertyName("order")]
    public string Order { get; init; }

    [JsonConstructor]
    public PgIndexColumn(string name, string order)
    {
        Name = name;
        Order = order;
    }
}
