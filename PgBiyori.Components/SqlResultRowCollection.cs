using Npgsql;
using System.Collections;

namespace PgBiyori.Components;
public class SqlResultRowCollection : IEnumerable<SqlResultRow>
{
    private List<SqlResultRow> _rows = new List<SqlResultRow>();
    public SqlResultRowCollection(NpgsqlDataReader dr, SqlResult parent)
    {
        Parent = parent;
        while (dr.Read())
        {
            _rows.Add(new SqlResultRow(dr, this));
        }
    }
    public SqlResult Parent { get; }

    public IEnumerator<SqlResultRow> GetEnumerator()
    {
        return ((IEnumerable<SqlResultRow>)_rows).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return ((IEnumerable)_rows).GetEnumerator();
    }
}