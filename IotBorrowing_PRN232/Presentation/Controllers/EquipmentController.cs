using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Core.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [Authorize]
    public class EquipmentController : ODataController
    {
        private readonly IEquipmentService _equipmentService;

        public EquipmentController(IEquipmentService equipmentService)
        {
            _equipmentService = equipmentService;
        }

        // OData Endpoint: GET /odata/Equipment
        [HttpGet] 
        [EnableQuery]
        public IActionResult Get()
        {
            var query = _equipmentService.GetEquipmentQueryable();
            return Ok(query);
        }

        // Standard REST Endpoint: GET /api/equipment
        [HttpGet("api/equipment")]
        [Produces("application/json", "application/xml")]
        public async Task<IActionResult> GetAllEquipmentApi(
            [FromQuery] int? categoryId,
            [FromQuery] int? equipmentTypeId,
            [FromQuery] string? search,
            [FromQuery] string? status)
        {
            var query = _equipmentService.GetEquipmentQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(e => e.CategoryId == categoryId.Value);
            }

            if (equipmentTypeId.HasValue && equipmentTypeId.Value > 0)
            {
                query = query.Where(e => e.EquipmentTypeId == equipmentTypeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(e => e.Status == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                query = query.Where(e => e.Name.Contains(term) || e.AssetCode.Contains(term));
            }

            var list = await query.ToArrayAsync();
            return Ok(list);
        }

        // 1. Admin duy nhất có quyền thêm hàng loạt thiết bị theo danh mục & số lượng
        [HttpPost("api/equipment/bulk")]
        [Authorize(Roles = "Admin")]
        [Consumes("application/json", "application/xml")]
        [Produces("application/json", "application/xml")]
        public async Task<IActionResult> BulkCreate([FromBody] BulkCreateEquipmentDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _equipmentService.BulkCreateEquipmentAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 2. Staff và Admin đều có quyền cập nhật trạng thái thiết bị (Available, Maintenance, Borrowed, v.v.)
        [HttpPut("api/equipment/{id}/status")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateEquipmentStatusDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _equipmentService.UpdateEquipmentStatusAsync(id, dto.Status);
            if (!success)
            {
                return NotFound(new { message = "Không tìm thấy thiết bị cần cập nhật!" });
            }

            return Ok(new { message = "Cập nhật trạng thái thiết bị thành công!" });
        }

        // 3. Admin cập nhật chi tiết thiết bị (Tên, Mã, Danh mục, Trạng thái)
        [HttpPut("api/equipment/{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateEquipment(int id, [FromBody] UpdateEquipmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var success = await _equipmentService.UpdateEquipmentAsync(id, dto);
            if (!success)
            {
                return NotFound(new { message = "Không tìm thấy thiết bị cần cập nhật!" });
            }

            return Ok(new { message = "Cập nhật thiết bị thành công!" });
        }

        // 4. Admin xóa thiết bị
        [HttpDelete("api/equipment/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEquipment(int id)
        {
            try
            {
                var success = await _equipmentService.DeleteEquipmentAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Không tìm thấy thiết bị cần xóa!" });
                }

                return Ok(new { message = "Đã xóa thiết bị thành công!" });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}