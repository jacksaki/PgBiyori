using PgBiyori.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleAppFramework;

namespace PgBiyoriCmd;

internal class InsertCommand
{
    private readonly AppConfig _config;

    public InsertCommand(AppConfig config)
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
    [Command("i")]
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
        sb.AppendLine($"INSERT INTO {table.FullName} (");
        sb.AppendLine(" "+ string.Join("\r\n,", table.Columns!.Select(x => x.Name)));
        sb.AppendLine(") VALUES (");
        sb.AppendLine(" " + string.Join("\r\n,", table.Columns!.Select(x => $"@{x.Name}")));
        sb.AppendLine(")");
        Console.WriteLine(sb.ToString());
    }
}