using Npgsql;
using System.Data;

namespace PgBiyori.Components;
public class SqlResultRow
{
    public SqlResultRow(NpgsqlDataReader dr, SqlResultRowCollection parent)
    {
        Parent = parent;
        Values = new object[parent.Parent.Columns.Count];
        dr.GetValues(Values);
    }
    public object? this[int columnIndex]=> Values[columnIndex];

    public object? this[string columnName] => Values[Parent.Parent.Columns.Where(x => x.ColumnName.Equals(columnName, StringComparison.OrdinalIgnoreCase)).First().ColumnIndex];
    public SqlResultRowCollection Parent { get; }
    public object[] Values { get; }
}