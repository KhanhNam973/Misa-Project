using System.ComponentModel;

namespace Misa.Core.Enum
{
    // Thay chữ "class" bằng "enum" ở đây
    public enum InactiveStatus : int
    {
        [Description("đang sử dụng")]
        Active = 0,

        [Description("ngừng sử dụng")]
        Inactive = 1
    }
}