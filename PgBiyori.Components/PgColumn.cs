using System.Text;

namespace PgBiyori.Components;

public class PgColumn
{
#pragma warning disable CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
    internal PgColumn(PgTable parent)
#pragma warning restore CS8618 // null 非許容のフィールドには、コンストラクターの終了時に null 以外の値が入っていなければなりません。'required' 修飾子を追加するか、Null 許容として宣言することを検討してください。
    {
        this.Parent = parent;
    }

    public PgTable Parent { get; }
    [DbColumn("COLUMN_NAME")]
    public string Name { get; private set; }
    [DbColumn("ORDINAL_POSITION")]
    public int OrdinalPosition { get; private set; }
    [DbColumn("DATA_TYPE")]
    public string Type { get; private set; }
    [DbColumn("IS_NULLABLE")]
    public bool IsNullable { get; private set; }
    [DbColumn("DEFAULT_VALUE")]
    public string? DefaultValue {get; private set; }
}
