namespace PgBiyori.Components;

[AttributeUsage(AttributeTargets.Field)]
public sealed class EnumTextAttribute(string text) : Attribute
{
    public string Text => text;
}
