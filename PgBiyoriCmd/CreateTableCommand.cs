using ConsoleAppFramework;
using PgBiyori.Components;
namespace PgBiyoriCmd;

internal class CreateTableCommand
{
    private readonly AppConfig _config;

    public CreateTableCommand(AppConfig config)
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
    [Command("c")]
    public async Task ShowCommand(string tableName, string? alias = null, string? schemaName = null, string? connectionString = null)
    {
        var conn= _config.GetConnectionString(alias, connectionString);
        var schema = _config.GetSchemaName(alias, schemaName);
        var table = new PgTable(schema, tableName);
        await table.RefreshAsync(conn);
        if(table.Type == PgTable.TableType.View || table.Type == PgTable.TableType.MaterializedView)
        {
            Console.WriteLine(table.ViewDefinition);
        }
        else
        {
            Console.WriteLine(await table.GetCreateTableSQLAsync(conn));
        }
    }
}
