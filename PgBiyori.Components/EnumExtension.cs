using System.Reflection;

namespace PgBiyori.Components;

public static class EnumExtension
{
    public static string GetEnumText(this Enum value)
    {
        var fieldInfo = value.GetType().GetField(value.ToString())!;
        return fieldInfo.GetCustomAttribute<EnumTextAttribute>()?.Text ?? value.ToString();
    }
}