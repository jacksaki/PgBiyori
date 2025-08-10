using ConsoleAppFramework;
using PgBiyori.Components;
using System.Text;
namespace PgBiyoriCmd;

public class SelectCommand
{
    private readonly AppConfig _config;

    public SelectCommand(AppConfig config)
    {
        _config = config;
    }

    /// <summary>
    /// show create table SQL.
    /// </summary>
    /// <param name="alias">-a, alias</param>
    /// <param name="schemaName">-s, schema name</param>
    /// <param name="tableName">-t, table_name</param>
    /// <param name="connectionString">-c, connection string</param>
    /// <returns></returns>
    [Command("s")]
    public async Task ShowCommand(string tableName, string? alias = null, string? schemaName = null, string? connectionString = null)
    {
        var conn = _config.GetConnectionString(alias, connectionString);
        var schema = _config.GetSchemaName(alias, schemaName);
        var table = new PgTable(schema, tableName);
        await table.RefreshAsync(conn);
        var sb=new StringBuilder();
        sb.AppendLine("SELECT");
        sb.AppendLine(" " + string.Join("\r\n,", table.Columns!.Select(x => x.Name)));
        sb.AppendLine("FROM");
        sb.AppendLine($" {table.FullName}");
        if (table.PrimryKey is not null)
        {
            sb.AppendLine("WHERE");
            sb.AppendLine(string.Join("\r\nAND", table.PrimryKey.Columns.Select(x => $"{x.Name} = @{x.Name}")));
            sb.AppendLine("ORDER BY");
            sb.AppendLine(" " + string.Join(",", table.PrimryKey.Columns.Select(x => x.Name)));
        }

        Console.WriteLine(sb.ToString());
    }
}
