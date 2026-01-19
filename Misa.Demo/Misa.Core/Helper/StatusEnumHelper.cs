using System;
using System.ComponentModel;
using System.Reflection;

namespace Misa.Core.Helper // Nên đổi namespace thành .Helper để tránh xung đột
{
    public class StatusEnumHelper
    {
        public static string GetDescription(System.Enum value)
        {
            if (value == null) return string.Empty;

            FieldInfo field = value.GetType().GetField(value.ToString());

            // Fix lỗi có thể xảy ra nếu field null
            if (field == null) return value.ToString();

            DescriptionAttribute attribute = field.GetCustomAttribute<DescriptionAttribute>();

            return attribute == null ? value.ToString() : attribute.Description;
        }
    }
}