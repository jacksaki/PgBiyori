using Npgsql;
using System.Collections;
using System.Data;
using ZLinq;
namespace PgBiyori.Components;
public class SqlResultColumnCollection : IEnumerable<SqlResultColumn>
{
    private List<SqlResultColumn> _columns;
    public SqlResultColumnCollection(NpgsqlDataReader dr, SqlResult parent)
    {
        Parent = parent;
        Count = dr.FieldCount;
        _columns = Enumerable.Range(0, Count).
            AsValueEnumerable().
            Select(i => new SqlResultColumn(dr, i, this)).ToList();
    }
    public int Count { get; }
    public SqlResult Parent { get; }
    public IEnumerator<SqlResultColumn> GetEnumerator()
    {
        return ((IEnumerable<SqlResultColumn>)_columns).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_columns).GetEnumerator();
    }
}