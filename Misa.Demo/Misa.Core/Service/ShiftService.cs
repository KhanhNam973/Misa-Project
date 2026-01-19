using ClosedXML.Excel;
using Misa.Core.DTO;
using Misa.Core.Entity;
using Misa.Core.Exception;
using Misa.Core.Interface.Repository;
using Misa.Core.Interface.Service;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Misa.Core.Service
{
    public class ShiftService : BaseService<Shift>, IShiftService
    {
        private readonly IShiftRepo _shiftRepo;
        public ShiftService(IShiftRepo shiftRepo) : base(shiftRepo)
        {
            _shiftRepo = shiftRepo;
        }
        /// <summary>
        /// Lấy các ca làm việc theo filter và phân trang
        /// </summary>
        public PageResultDTO<Shift> GetByFilter(ShiftFilterDTO? filter, int? pageIndex, int? pageSize)
        {
            return _shiftRepo.GetByFilter(filter, pageIndex, pageSize);
        }
        /// <summary>
        /// Lấy các ca làm việc theo mã ca
        /// </summary>
        public Shift GetByShiftCode(string shiftCode)
        {
            return _shiftRepo.GetByShiftCode(shiftCode);
        }
        /// <summary>
        /// Hàm phân trang (test)
        /// </summary>
        public List<Shift> GetPaging(int pageIndex, int pageSize)
        {
            return _shiftRepo.GetPaging(pageIndex, pageSize);
        }
        /// <summary>
        /// Insert ca mới
        /// </summary>
        public override Shift Insert(Shift entity)
        {
            // Tự động gán ngày tạo và ngày sửa
            entity.CreatedDate = DateTime.Now;
            entity.ModifiedDate = DateTime.Now;
            ValidateInfor(entity);
            var shiftInDb = _shiftRepo.GetByShiftCode(entity.ShiftCode);
            if(shiftInDb != null)
            {
                throw new ValidateException($"Ca làm việc <b><{entity.ShiftCode}></b> đã tồn tại. Vui lòng kiểm tra lại");
            }

            return base.Insert(entity); // gọi BaseRepo.Insert
        }
        /// <summary>
        /// Update ca trong database
        /// </summary>
        public override Shift Update(Shift entity)
        {
            // Tự động gán ngày sửa
            entity.ModifiedDate = DateTime.Now;
            ValidateInfor(entity);
            var shiftInDb = _shiftRepo.GetByShiftCode(entity.ShiftCode);
            if (shiftInDb != null && shiftInDb.ShiftId!=entity.ShiftId)
            {
                throw new ValidateException($"Ca làm việc <b><{entity.ShiftCode}></b> đã tồn tại. Vui lòng kiểm tra lại");
            }

            return base.Update(entity); // gọi BaseRepo.Update
        }

        //Excel
        /// <summary>
        /// Viết các ca làm việc được filter thành file excel
        /// </summary>
        public byte[] ExportToExcel(ShiftFilterDTO? filter)
        {
            // 1. Lấy dữ liệu (Truyền null paging để lấy tất cả theo filter)
            var result = _shiftRepo.GetByFilter(filter, null, null);
            var shifts = result.Items.ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Danh sách ca");

                // 2. Tạo Header
                string[] headers = {
            "STT", "Mã ca", "Tên ca", "Giờ bắt đầu ca", "Giờ kết thúc ca",
            "Bắt đầu nghỉ giữa ca", "Kết thúc nghỉ giữa ca", "Thời gian làm việc (giờ)", "Thời gian nghỉ giữa ca (giờ)",
            "Trạng thái", "Người tạo", "Ngày tạo", "Người sửa", "Ngày sửa", "Mô tả"
        };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                // 3. Đổ dữ liệu
                int rowIdx = 2;
                for (int i = 0; i < shifts.Count; i++)
                {
                    var item = shifts[i];

                    worksheet.Cell(rowIdx, 1).Value = i + 1;
                    worksheet.Cell(rowIdx, 2).Value = item.ShiftCode;
                    worksheet.Cell(rowIdx, 3).Value = item.ShiftName;

                    // XỬ LÝ NULL CHO CÁC TRƯỜNG: Nếu null thì gán chuỗi rỗng ""
                    worksheet.Cell(rowIdx, 4).Value = item.BeginShiftTime.ToString(@"hh\:mm");
                    worksheet.Cell(rowIdx, 5).Value = item.EndShiftTime.ToString(@"hh\:mm");

                    // Dùng toán tử ?. và ?? "" để để trống nếu null
                    worksheet.Cell(rowIdx, 6).Value = item.BeginBreakTime?.ToString(@"hh\:mm") ?? "";
                    worksheet.Cell(rowIdx, 7).Value = item.EndBreakTime?.ToString(@"hh\:mm") ?? "";

                    worksheet.Cell(rowIdx, 8).Value = item.WorkingTime;
                    worksheet.Cell(rowIdx, 9).Value = item.BreakingTime;

                    worksheet.Cell(rowIdx, 10).Value = item.Inactive ? "Ngừng sử dụng" : "Đang sử dụng";

                    // Thông tin hệ thống (String có thể null)
                    worksheet.Cell(rowIdx, 11).Value = item.CreatedBy ?? "";
                    worksheet.Cell(rowIdx, 12).Value = item.CreatedDate;
                    worksheet.Cell(rowIdx, 13).Value = item.ModifiedBy ?? "";
                    worksheet.Cell(rowIdx, 14).Value = item.ModifiedDate;

                    worksheet.Cell(rowIdx, 15).Value = item.Description ?? "";

                    // Kẻ bảng cho hàng
                    worksheet.Range(rowIdx, 1, rowIdx, 15).Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                    worksheet.Range(rowIdx, 1, rowIdx, 15).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                    rowIdx++;
                }

                worksheet.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
        /// <summary>
        /// Đổi trạng thái nhiều ca
        /// </summary
        public int ChangeStatusMultipleShift(bool inactive, MultipleShiftProcessDTO shiftProcessDTO)
        {
            return _shiftRepo.ChangeStatusMultipleShift(inactive, shiftProcessDTO);
        }
        /// <summary>
        /// Xóa nhiều ca cùng lúc
        /// </summary>
        public int DeleteMultiple(List<string> ids)
        {
            return _shiftRepo.DeleteMultiple(ids);
        }

        public void ValidateInfor(Shift shift)
        {
            if (shift.ShiftCode.Length > 20)
            {
                throw new ValidateException("Mã ca không được quá 20 kí tự");
            }
            if (shift.ShiftName.Length > 50)
            {
                throw new ValidateException("Tên ca không được quá 50 kí tự");
            }

            if (shift.BeginShiftTime == shift.EndShiftTime)
            {
                throw new ValidateException("Giờ hết ca không được bằng giờ vào ca.");
            }

            if (shift.BeginBreakTime.HasValue && !shift.EndBreakTime.HasValue)
            {
                throw new ValidateException("Bạn đã nhập thời gian bắt đầu nghỉ giữa ca nhưng chưa nhập thời gian kết thúc nghỉ giữa ca. Vui lòng kiểm tra lại.");
            }

            if (!shift.BeginBreakTime.HasValue && shift.EndBreakTime.HasValue)
            {
                throw new ValidateException("Bạn đã nhập thời gian kết thúc nghỉ giữa ca nhưng chưa nhập thời gian bắt đầu nghỉ giữa ca. Vui lòng kiểm tra lại.");
            }

            if (shift.BeginBreakTime.HasValue && shift.EndBreakTime.HasValue)
            {
                if (shift.BeginBreakTime == shift.EndBreakTime)
                {
                    throw new ValidateException("Giờ bắt đầu nghỉ không được bằng giờ kết thúc nghỉ");
                }
            }
        }
    }
}
