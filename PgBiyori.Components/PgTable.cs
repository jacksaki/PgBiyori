using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Text;
using System.Xml.Linq;
using ZLinq;
namespace PgBiyori.Components;

public class PgTable(string schemaName, string tableName)
{
    public int Oid { get; private set; }
   
    public string SchemaName => schemaName;
    public string TableName => tableName;
    public string FullName => $"{SchemaName}.{TableName}";
    public PgColumn[]? Columns { get; private set; }
    public PgIndex[]? Indexes { get;private set; }
    public PgConstraint[]? Constraints { get; private set; }    
    private bool _refreshed;

    public async Task<PgTable[]?> GetDependTablesAsync(string connectionString)
    {
        var sql = $@"WITH RECURSIVE deps AS (
	SELECT
	 c.oid
	,n.nspname
	,c.relname
	,c.relkind
	FROM
	 pg_class c
	INNER JOIN pg_namespace n ON (c.relnamespace = n.oid)
	WHERE
	n.nspname = @schema_name
	AND c.relname = @object_name
	UNION ALL
	SELECT
	 d.refobjid AS oid
	,ns.nspname
	,cl.relname
	,cl.relkind
	FROM
	 pg_rewrite r
	INNER JOIN pg_depend d ON (r.oid = d.objid)
	INNER JOIN deps ON (r.ev_class = deps.oid)
	INNER JOIN pg_class cl ON (d.refobjid = cl.oid)
	INNER JOIN pg_namespace ns ON (cl.relnamespace = ns.oid)
	WHERE
	d.classid = 'pg_rewrite'::regclass
	AND d.deptype = 'n'
)
SELECT DISTINCT
 nspname AS SCHEMA_NAME
,relname AS TABLE_NAME
FROM
 deps
WHERE
relkind = 'r'
ORDER BY
 nspname
,relname";
        using (var q = new PgQuery(connectionString))
        {
            var result = await q.GetSqlResultAsync(sql, new Dictionary<string, object>
            {
                { "schema_name", SchemaName },
                { "object_name", TableName }
            });
            return result.Rows.AsValueEnumerable().Select(x => new PgTable(x["SCHEMA_NAME"]!.ToString()!, x["TABLE_NAME"]!.ToString()!)).ToArray();
        }
    }

    private string GetCreateTableSQL()
    {
        var sb = new StringBuilder();
        sb.AppendLine(
            System.Globalization.CultureInfo.InvariantCulture,
            $"CREATE TABLE {FullName} ("
        );

        var maxNameLength = this.Columns!.Max(c => c.Name.Length);
        var maxTypeLength = this.Columns!.Max(c => c.Type.Length);
        var maxDefaultLength = this.Columns!.Max(c => c.DefaultValue?.Length > 0 ? c.DefaultValue?.Length + "DEFAULT ".Length : 0);

        for (int i = 0; i < this.Columns!.Length; i++)
        {
            var c = Columns[i];

            // DEFAULTが空なら空文字に
            var defaultText = string.IsNullOrEmpty(c.DefaultValue) ? "" : $"DEFAULT {c.DefaultValue}";

            // NULLABLE表示
            var nullText = c.IsNullable ? string.Empty : "NOT NULL";

            var comma = (i == 0) ? " " : ",";

            // 左揃えで幅合わせ、余白はスペースで埋める
            var line = string.Format(
                System.Globalization.CultureInfo.InvariantCulture,
                "{0}{1,-" + maxNameLength + "} {2,-" + maxTypeLength + "} {3,-" + maxDefaultLength + "} {4}",
                comma,
                c.Name,
                c.Type,
                defaultText,
                nullText
                );

            sb.AppendLine(line.TrimEnd());
        }

        sb.AppendLine(");");
        return sb.ToString();
    }

    public PgConstraint? PrimryKey => this.Constraints?.FirstOrDefault(c => c.Definition.StartsWith("PRIMARY KEY", StringComparison.OrdinalIgnoreCase));

    private string GetPrimaryKeySQL()
    {
        if (this.PrimryKey is null)
        {
            return string.Empty;
        }
        var columns = string.Join(", ", this.PrimryKey.Columns.Select(c => c.Name));
        return $"ALTER TABLE {FullName} ADD CONSTRAINT {this.PrimryKey.Name} PRIMARY KEY({columns});";
    }

    public async Task<string> GetCreateTableSQLAsync(string connectionString)
    {
        if (!_refreshed)
        {
            await RefreshAsync(connectionString);
        }
        var sb = new StringBuilder();
        sb.AppendLine(GetCreateTableSQL());
        sb.AppendLine(GetPrimaryKeySQL());
        foreach(var index in Indexes ?? Array.Empty<PgIndex>())
        {
            sb.AppendLine(index.GetCreateIndexSQL());
        }

        return sb.ToString();
    }

    public enum TableType
    {
        [EnumText("PARTITIONED TABLE")]
        PartitionedTable,
        [EnumText("BASE TABLE")]
        BaseTable,
        [EnumText("VIEW")]
        View,
        [EnumText("MATERIALIZED VIEW")]
        MaterializedView,
        [EnumText("FOREIGN TABLE")]
        ForeignTable
    }

    public TableType Type { get; private set; }

    public async Task RefreshAsync(string connectionString)
    {
        await InitTableTypeAsync(connectionString);
        await Task.WhenAll(
            InitColumnsAsync(connectionString),
            InitIndexesAsync(connectionString),
            InitConstraintsAsync(connectionString),
            InitViewDefinitionAsync(connectionString)
        );
        _refreshed = true;
    }
    public string? ViewDefinition { get; private set; }
    public async Task InitViewDefinitionAsync(string connectionString)
    {
        if (this.Type != TableType.View && this.Type != TableType.MaterializedView)
        {
            return;
        }
        var sql = $"SELECT pg_get_viewdef(@oid, true) AS VIEW_DEFINITION";
        using (var q = new PgQuery(connectionString))
        {
            var result = await q.ExecuteScalarAsync<string>(sql, new Dictionary<string, object>
            {
                { "oid", this.Oid }
            });
            var sb = new StringBuilder();
            sb.AppendLine(CultureInfo.InvariantCulture, $"CREATE OR REPLACE VIEW {this.FullName} AS");
            sb.AppendLine(result.Trim());
            this.ViewDefinition = sb.ToString();
        }
    }

    public async Task InitTableTypeAsync(string connectionString)
    {
        var sql = $@"SELECT
    c.oid AS OID
,CASE WHEN c.relkind = 'r' AND pt.partrelid IS NOT NULL THEN 'PARTITIONED TABLE'
      WHEN c.relkind = 'r' THEN 'BASE TABLE'
      WHEN c.relkind = 'v' THEN 'VIEW'
      WHEN c.relkind = 'm' THEN 'MATERIALIZED VIEW'
      WHEN c.relkind = 'f' THEN 'FOREIGN TABLE'
      ELSE c.relkind::text
 END AS TABLE_TYPE
FROM
 pg_class c
INNER JOIN pg_namespace n ON (n.oid = c.relnamespace)
LEFT OUTER JOIN pg_partitioned_table pt ON (c.oid = pt.partrelid)
WHERE
n.nspname = @schema_name
AND c.relname = @table_name
AND c.relkind IN ('r', 'v', 'm', 'f')
";
        using (var q = new PgQuery(connectionString))
        {
            var result = await q.GetFirstRowAsync(sql, new Dictionary<string, object>
            {
                { "schema_name", SchemaName },
                { "table_name", TableName }
            });

            this.Oid = result!["OID"]!.ToInt32(0)!;
            this.Type = result!["TABLE_TYPE"]!.ToString() switch
            {
                "PARTITIONED TABLE" => TableType.PartitionedTable,
                "BASE TABLE" => TableType.BaseTable,
                "VIEW" => TableType.View,
                "MATERIALIZED VIEW" => TableType.MaterializedView,
                "FOREIGN TABLE" => TableType.ForeignTable,
                _ => throw new InvalidOperationException("Unknown table type")
            };
        }
    }

    public async Task InitConstraintsAsync(string connectionString)
    {
        if(this.Type != TableType.BaseTable && this.Type != TableType.PartitionedTable)
        {
            this.Constraints = Array.Empty<PgConstraint>();
            return;
        }
        var sql = $@"SELECT
 c.relname AS TABLE_NAME
,con.conname AS CONSTRAINT_NAME
,pg_get_constraintdef(con.oid) AS CONSTRAINT_DEF
,CASE WHEN con.contype = 'p' THEN (
  SELECT
   jsonb_agg(jsonb_build_object('column_name', a.attname,'order', 'ASC') ORDER BY ordinality)
  FROM
   unnest(con.conkey) WITH ORDINALITY AS cols(attnum, ordinality)
  INNER JOIN pg_attribute a ON (a.attrelid = c.oid AND a.attnum = cols.attnum)
) ELSE NULL END AS COLUMNS
FROM
 pg_constraint con
INNER JOIN pg_class c ON (c.oid = con.conrelid)
INNER JOIN pg_namespace n ON (n.oid = c.relnamespace)
WHERE
n.nspname = @schema_name
AND c.relname = @table_name
ORDER BY
 con.contype DESC
,con.conname";
        using (var q = new PgQuery(connectionString))
        {
            var result = await q.GetSqlResultAsync(sql, new Dictionary<string, object>
            {
                { "schema_name", SchemaName },
                { "table_name", TableName }
            });
            this.Constraints = result.Rows.AsValueEnumerable().Select(x => x.Create<PgConstraint, PgTable>(this)).ToArray();
        }
    }

    private async Task InitIndexesAsync(string connectionString)
    {
        if(this.Type != TableType.BaseTable && this.Type != TableType.PartitionedTable)
        {
            this.Indexes = Array.Empty<PgIndex>();
            return;
        }   
        var sql = $@"SELECT
 ci.relname AS INDEX_NAME
,i.indisunique AS IS_UNIQUE
,jsonb_agg(jsonb_build_object('column_name', a.attname,'order', CASE WHEN (i.indoption[x.ordinality-1] & 1) = 1 THEN 'DESC' ELSE 'ASC' END) ORDER BY x.ordinality) AS COLUMNS
FROM
 pg_index i
INNER JOIN pg_class ci ON (ci.oid = i.indexrelid)
INNER JOIN pg_class ct ON (ct.oid = i.indrelid)
INNER JOIN pg_namespace ni ON (ni.oid = ci.relnamespace)
INNER JOIN pg_namespace nt ON (nt.oid = ct.relnamespace)
INNER JOIN LATERAL unnest(i.indkey) WITH ORDINALITY AS x(attnum, ordinality) ON true
INNER JOIN pg_attribute a ON (a.attrelid = ct.oid AND a.attnum = x.attnum)
WHERE
nt.nspname = @schema_name
AND ct.relname = @table_name
AND NOT i.indisprimary
GROUP BY
 ci.relname
,i.indisunique
ORDER BY
 ci.relname";
        using (var q = new PgQuery(connectionString))
        {
            var result = await q.GetSqlResultAsync(sql, new Dictionary<string, object>
            {
                { "schema_name", SchemaName },
                { "table_name", TableName }
            });
            this.Indexes = result.Rows.AsValueEnumerable().Select(x => x.Create<PgIndex,PgTable>(this)).ToArray();
        }
    }
    private async Task InitColumnsAsync(string connectionString)
    {
        var sql = $@"SELECT
 a.attname AS COLUMN_NAME
,a.attnum AS ORDINAL_POSITION
,pg_catalog.format_type(a.atttypid, a.atttypmod) AS DATA_TYPE
,NOT a.attnotnull AS IS_NULLABLE
,pg_get_expr(ad.adbin, ad.adrelid) AS DEFAULT_VALUE
FROM pg_class c
INNER JOIN pg_namespace n ON (n.oid = c.relnamespace)
INNER JOIN pg_attribute a ON (a.attrelid = c.oid AND a.attnum > 0 AND NOT a.attisdropped)
LEFT OUTER JOIN pg_attrdef ad ON (a.attrelid = ad.adrelid AND a.attnum = ad.adnum)
WHERE
n.nspname = @schema_name
AND c.relname = @table_name
AND c.relkind = 'r'
ORDER BY
 a.attnum";
        using (var q = new PgQuery(connectionString))
        {
            var result = await q.GetSqlResultAsync(sql, new Dictionary<string, object>
            {
                { "schema_name", SchemaName },
                { "table_name", TableName }
            });
            this.Columns = result.Rows.AsValueEnumerable().Select(x => x.Create<PgColumn, PgTable>(this)).ToArray();
        }
    }

    public override string ToString()
    {
        return $"{SchemaName}.{TableName}";
    }
}
