using ConsoleAppFramework;
using PgBiyori.Components;
using System.Text;
namespace PgBiyoriCmd;

internal class UpdateCommand
{
    private readonly AppConfig _config;

    public UpdateCommand(AppConfig config)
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
    [Command("u")]
    public async Task ShowCommand(string tableName, string? alias = null, string? schemaName = null, string? connectionString = null)
    {
        var conn = _config.GetConnectionString(alias, connectionString);
        var schema = _config.GetSchemaName(alias, schemaName);
        var table = new PgTable(schema, tableName);
        await table.RefreshAsync(conn);
        if (table.Type != PgTable.TableType.BaseTable && table.Type != PgTable.TableType.PartitionedTable)
        {
            Console.WriteLine($"Table {table.FullName} is not a base table or partition table.");
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine($"UPDATE {table.FullName} SET");
        var pkColumns = table.PrimryKey?.Columns?.Select(x => x.Name) ?? Array.Empty<string>();

        var cols = table.Columns!.Where(x => !pkColumns.Contains(x.Name));
        sb.AppendLine(" " + string.Join("\r\n,", cols.Select(x => $"{x.Name} = @{x.Name}")));

        if (table.PrimryKey is not null)
        {
            sb.AppendLine("WHERE");
            sb.AppendLine(string.Join("\r\nAND", table.PrimryKey.Columns.Select(x => $"{x.Name} = @{x.Name}")));
        }

        Console.WriteLine(sb.ToString());
    }
}

