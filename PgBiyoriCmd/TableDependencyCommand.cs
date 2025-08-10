using PgBiyori.Components;
using ConsoleAppFramework;

namespace PgBiyoriCmd;

internal class TableDependencyCommand
{
    private readonly AppConfig _config;

    public TableDependencyCommand(AppConfig config)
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
    [Command("p")]
    public async Task ShowCommand(string tableName, string? alias = null, string? schemaName = null, string? connectionString = null)
    {
        var conn = _config.GetConnectionString(alias, connectionString);
        var schema = _config.GetSchemaName(alias, schemaName);
        var table = new PgTable(schema, tableName);
        var results = await table.GetDependTablesAsync(conn) ?? Array.Empty<PgTable>();
        foreach(var result in results)
        {
            Console.WriteLine($"{result.SchemaName}.{result.TableName}");
        }   
    }
}
