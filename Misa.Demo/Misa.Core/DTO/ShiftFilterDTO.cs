using System;
using System.Collections.Generic;

namespace Misa.Core.DTO
{
    public enum StringFilterType : int
    {
        None = 0,        // Không lọc
        Contains = 1,    // Chứa
        NotContains = 2, // Không chứa
        StartsWith = 3,  // Bắt đầu với
        EndsWith = 4     // Kết thúc với
    }

    public enum SortOrder : int
    {
        None = 0,  // Không sắp xếp
        Asc = 1,   // Tăng dần
        Desc = 2   // Giảm dần
    }

    public enum NumberDateFilterType : int
    {
        None = 0,
        Equal = 1,
        NotEqual = 2,
        LessThan = 3,
        LessThanOrEqual = 4,
        GreaterThan = 5,
        GreaterThanOrEqual = 6
    }

    // DTO cho từng sort theo client gửi
    public class SortItem
    {
        public string Field { get; set; } = string.Empty;
        public SortOrder Order { get; set; } = SortOrder.None;
    }

    // DTO filter chính
    public class ShiftFilterDTO
    {
        // Các trường filter
        public string? KeyWord { get; set; }
        public string? ShiftCode { get; set; }
        public StringFilterType ShiftCodeFilter { get; set; } = StringFilterType.None;

        public string? ShiftName { get; set; }
        public StringFilterType ShiftNameFilter { get; set; } = StringFilterType.None;

        public string? CreatedBy { get; set; }
        public StringFilterType CreatedByFilter { get; set; } = StringFilterType.None;

        public string? ModifiedBy { get; set; }
        public StringFilterType ModifiedByFilter { get; set; } = StringFilterType.None;

        public TimeSpan? BeginShiftTime { get; set; }
        public NumberDateFilterType BeginShiftTimeFilter { get; set; } = NumberDateFilterType.None;

        public TimeSpan? EndShiftTime { get; set; }
        public NumberDateFilterType EndShiftTimeFilter { get; set; } = NumberDateFilterType.None;

        public decimal? WorkingTime { get; set; }
        public NumberDateFilterType WorkingTimeFilter { get; set; } = NumberDateFilterType.None;

        public decimal? BreakingTime { get; set; }
        public NumberDateFilterType BreakingTimeFilter { get; set; } = NumberDateFilterType.None;

        public DateTime? CreatedDate { get; set; }
        public NumberDateFilterType CreatedDateFilter { get; set; } = NumberDateFilterType.None;

        public DateTime? ModifiedDate { get; set; }
        public NumberDateFilterType ModifiedDateFilter { get; set; } = NumberDateFilterType.None;

        public bool? Inactive { get; set; }

        // Danh sách sort theo client gửi
        public List<SortItem>? Sorts { get; set; }
    }
}
