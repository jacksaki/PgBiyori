using Npgsql;

namespace PgBiyori.Components;
public class SqlResult
{
    public SqlResult(NpgsqlDataReader dr)
    {
        Columns = new SqlResultColumnCollection(dr, this);
        Rows = new SqlResultRowCollection(dr, this);
    }
    public SqlResultColumnCollection Columns { get; }
    public SqlResultRowCollection Rows { get; }
}