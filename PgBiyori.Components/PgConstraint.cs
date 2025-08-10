using System.Text.Json;

namespace PgBiyori.Components;

public class PgConstraint
{
#pragma warning disable CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
    public PgConstraint(PgTable parent)
#pragma warning restore CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
    {
        this.Parent = parent;
    }
    public PgTable Parent { get; }

    [DbColumn("CONSTRAINT_NAME")]
    public string Name { get; private set; }
    [DbColumn("CONSTRAINT_DEF")]
    public string Definition { get; private set; }

    [DbColumn("COLUMNS")]
#pragma warning disable CS0649 
    private string? _columnsJson;
#pragma warning restore CS0649 

    private PgIndexColumn[] _columns;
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
}
