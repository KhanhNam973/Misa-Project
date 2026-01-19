using Misa.Core.Attribute;
using System;
using System.ComponentModel.DataAnnotations;

namespace Misa.Core.Entity
{
    [TableName("shift")]
    public class Shift
    {
        [Key]
        [ColumnName("shift_id")]
        public Guid ShiftId { get; set; }

        [ColumnName("shift_code")]
        [Required(ErrorMessage = "Mã ca làm việc không được để trống")]
        public string ShiftCode { get; set; }

        [ColumnName("shift_name")]
        [Required(ErrorMessage = "Tên ca làm việc không được để trống")]
        public string ShiftName { get; set; }

        [ColumnName("begin_shift_time")]
        [Required(ErrorMessage = "Thời gian bắt đầu ca không được để trống")]
        public TimeSpan BeginShiftTime { get; set; }

        [ColumnName("end_shift_time")]
        [Required(ErrorMessage = "Thời gian kết thúc ca không được để trống")]
        public TimeSpan EndShiftTime { get; set; }

        [ColumnName("begin_break_time")]
        public TimeSpan? BeginBreakTime { get; set; }

        [ColumnName("end_break_time")]
        public TimeSpan? EndBreakTime { get; set; }

        [ColumnName("working_time")]
        public decimal WorkingTime { get; set; }

        [ColumnName("breaking_time")]
        public decimal BreakingTime { get; set; }

        [ColumnName("inactive")]
        public bool Inactive { get; set; }

        [Required(ErrorMessage = "Người tạo không được để trống")]
        [ColumnName("created_by")]
        public string? CreatedBy { get; set; }

        [ColumnName("created_date")]
        public DateTime? CreatedDate { get; set; }

        [ColumnName("modified_by")]
        public string? ModifiedBy { get; set; }

        [ColumnName("modified_date")]
        public DateTime? ModifiedDate { get; set; }

        [ColumnName("description")]
        public string? Description { get; set; }
    }
}
