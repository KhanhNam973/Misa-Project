using Microsoft.AspNetCore.Mvc;
using Misa.Core.DTO;
using Misa.Core.Entity;
using Misa.Core.Exception;
using Misa.Core.Interface.Service;

namespace Misa.Api.Controllers
{
    [Route("api/shift")]
    [ApiController]
    public class ShiftController : ControllerBase
    {
        private readonly IShiftService _shiftService;

        public ShiftController(IShiftService shiftService)
        {
            _shiftService = shiftService;
        }

        // GET: api/shift
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            var shifts = _shiftService.GetAll();
            return Ok(shifts);
        }
        // GET: api/shift/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            var shift = _shiftService.GetById(id);
            if (shift == null)
                return NotFound(new { Message = $"Shift với id {id} không tìm được" });

            return Ok(shift);
        }

        // POST: api/shift
        [HttpPost]
        public IActionResult Insert([FromBody] Shift shift)
        {
            try
            {
                var inserted = _shiftService.Insert(shift);
                return CreatedAtAction(nameof(GetById), new { id = inserted.ShiftId }, inserted);
            }
            catch (ValidateException ex)
            {
                // Trả về danh sách lỗi validate
                return BadRequest(new { Errors = ex.Errors });
            }
        }

        // PUT: api/shift/{id}
        [HttpPut]
        public IActionResult Update([FromBody] Shift shift)
        {

            try
            {
                var updated = _shiftService.Update(shift);
                return Ok(updated);
            }
            catch (ValidateException ex)
            {
                return BadRequest(new { Errors = ex.Errors });
            }
        }

        // DELETE: api/shift/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(string id)
        {
            var success = _shiftService.Delete(id);
            if (!success)
                return NotFound(new { Message = $"Shift với id {id} không tìm được" });

            return Ok("Xóa bản ghi thành công");
        }

        // POST: api/shift/filter?pageIndex=1&pageSize=10
        [HttpPost("filter")]
        public IActionResult GetByFilter([FromBody] ShiftFilterDTO? filter, int pageIndex = 1, int pageSize = 10)
        {
            var list = _shiftService.GetByFilter(filter, pageIndex, pageSize);
            return Ok(list);
        }
        // POST: api/shift/export
        [HttpPost("export")]
        public IActionResult ExportToExcel([FromBody] ShiftFilterDTO? filter)
        {
            try
            {

                byte[] fileContents = _shiftService.ExportToExcel(filter);

                // Định dạng tên file: Danh_sach_ca_lam_viec_20240115_1030.xlsx
                string fileName = $"Danh_sach_ca_lam_viec_{DateTime.Now:yyyyMMdd_HHmm}.xlsx";

                return File(
                    fileContents,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    fileName
                );
            }
            catch (Exception ex)
            {
                // Trả về lỗi nếu quá trình tạo file gặp sự cố
                return StatusCode(500, new
                {
                    DevMsg = ex.Message,
                    UserMsg = "Có lỗi xảy ra khi xuất file Excel"
                });
            }
        }
        [HttpPost("deletemultiple")]
        public IActionResult DeleteMultiple([FromBody] MultipleShiftProcessDTO dto)
        {
            try
            {
                var result = _shiftService.DeleteMultiple(dto.ShiftId);
                return Ok($"Có {result} bản ghi đã được xóa.");
            }
            catch (ValidateException ex)
            {
                {
                    return BadRequest(new { Errors = ex.Errors });
                }

            }
        }

        [HttpPost("statusmultiple")]
        public IActionResult ChangeStatusMultiple([FromBody] MultipleShiftProcessDTO dto, [FromQuery] bool inactive)
        {
            try
            {
                var result = _shiftService.ChangeStatusMultipleShift(inactive, dto);
                return Ok($"Có {result} bản ghi đã được cập nhật trạng thái.");
            }
            catch (ValidateException ex)
            {
                return BadRequest(new { Errors = ex.Errors });
            }
        }
    }
}
