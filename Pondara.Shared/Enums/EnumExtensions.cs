using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;

namespace Pondara.Shared.Enums;

public static class EnumExtensions
{
    public static string GetDescription(this Enum value)
    {
        Type type = value.GetType();

        string name = Enum.GetName(type, value);
        if (name == null) return value.ToString();

        FieldInfo field = type.GetField(name);

        var attribute = field?.GetCustomAttribute(typeof(DescriptionAttribute)) as DescriptionAttribute;

        return attribute?.Description ?? name;
    }
}
