namespace PgBiyori.Components;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class DbColumnAttribute(string columnName, string? dateFormat) : Attribute 
{
    public DbColumnAttribute(string columnName) : this(columnName, null) { }
    public string ColumnName => columnName;
    public string? DateFormat => dateFormat;
}