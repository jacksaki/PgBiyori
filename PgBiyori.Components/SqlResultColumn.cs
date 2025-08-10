using Npgsql;

namespace PgBiyori.Components;
public class SqlResultColumn(NpgsqlDataReader dr, int index, SqlResultColumnCollection parent)
{
    public SqlResultColumnCollection Parent => parent;
    public string ColumnName { get; }= dr.GetName(index);
    public int ColumnIndex => index;
    public Type DataType { get; }=dr.GetFieldType(index);
}