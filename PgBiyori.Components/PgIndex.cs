using System.Globalization;
using System.Text;
using System.Text.Json;

namespace PgBiyori.Components;

public class PgIndex
{
#pragma warning disable CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
    public PgIndex(PgTable parent)
#pragma warning restore CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
    {
        this.Parent = parent;
    }

    public PgTable Parent { get; }
    [DbColumn("INDEX_NAME")]
    public string Name { get; private set; }
    [DbColumn("IS_UNIQUE")]
    public bool IsUnique { get; private set; }
    [DbColumn("COLUMNS")]
#pragma warning disable CS0649 
    private string? _columnsJson;
#pragma warning restore CS0649

    private PgIndexColumn[]_columns;
    public PgIndexColumn[] Columns
    {
        get
        {
            if (_columns is null)
            {
                _columns = JsonSerializer.Deserialize<PgIndexColumn[]>(_columnsJson!) ?? Array.Empty<PgIndexColumn>();
            }
            return _columns;
        }
    }
    internal string GetCreateIndexSQL()
    {
        var sb = new StringBuilder();
        sb.Append("CREATE ");
        if (IsUnique)
        {
            sb.Append("UNIQUE ");
        }
        sb.Append(CultureInfo.InvariantCulture, $"INDEX {this.Name} ON {this.Parent.FullName} (");
        sb.Append(string.Join(", ", Columns.Select(c => c.Name)));
        sb.Append(");");
        return sb.ToString();
    }
}
