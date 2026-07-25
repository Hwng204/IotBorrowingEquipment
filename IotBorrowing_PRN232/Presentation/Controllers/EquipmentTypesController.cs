using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentTypesController : ControllerBase
    {
        private readonly IotBorrowingContext _context;

        public EquipmentTypesController(IotBorrowingContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetEquipmentTypes([FromQuery] int? categoryId, [FromQuery] string? search)
        {
            var query = _context.EquipmentTypes.AsNoTracking().AsQueryable();

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(t => t.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim().ToLower();
                query = query.Where(t => t.Name.ToLower().Contains(keyword) 
                                      || (t.Description != null && t.Description.ToLower().Contains(keyword))
                                      || (t.Code != null && t.Code.ToLower().Contains(keyword)));
            }

            var result = await query.Select(t => new EquipmentTypeDto
            {
                Id = t.Id,
                CategoryId = t.CategoryId,
                CategoryCode = t.Category != null ? (t.Category.Code ?? "CAT") : "CAT",
                CategoryName = t.Category != null ? t.Category.Name : "",
                Code = t.Code ?? "TYP",
                Name = t.Name,
                Description = t.Description,
                Image = t.Image,
                Specification = t.Specification,
                AvailableCount = t.Equipment.Count(e => e.Status == "Available"),
                TotalCount = t.Equipment.Count()
            }).ToListAsync();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEquipmentTypeById(int id)
        {
            var t = await _context.EquipmentTypes
                .AsNoTracking()
                .Include(type => type.Category)
                .Include(type => type.Equipment)
                .FirstOrDefaultAsync(type => type.Id == id);

            if (t == null) return NotFound();

            var dto = new EquipmentTypeDto
            {
                Id = t.Id,
                CategoryId = t.CategoryId,
                CategoryCode = t.Category != null ? (t.Category.Code ?? "CAT") : "CAT",
                CategoryName = t.Category != null ? t.Category.Name : "",
                Code = t.Code ?? "TYP",
                Name = t.Name,
                Description = t.Description,
                Image = t.Image,
                Specification = t.Specification,
                AvailableCount = t.Equipment.Count(e => e.Status == "Available"),
                TotalCount = t.Equipment.Count()
            };

            return Ok(dto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateEquipmentType([FromBody] EquipmentTypeDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Tên mẫu thiết bị không được để trống." });
            }

            var category = await _context.Categories.FindAsync(dto.CategoryId);
            if (category == null)
            {
                return BadRequest(new { message = "Danh mục không tồn tại." });
            }

            var codeToUse = !string.IsNullOrWhiteSpace(dto.Code) ? dto.Code.Trim().ToUpper() : "TYP";

            if (await _context.EquipmentTypes.AnyAsync(t => t.CategoryId == dto.CategoryId && t.Code.ToUpper() == codeToUse))
            {
                return BadRequest(new { message = $"Mã mẫu thiết bị '{codeToUse}' đã tồn tại trong danh mục này. Vui lòng chọn mã khác!" });
            }

            var entity = new EquipmentType
            {
                CategoryId = dto.CategoryId,
                Code = codeToUse,
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim(),
                Image = dto.Image?.Trim(),
                Specification = dto.Specification?.Trim()
            };

            _context.EquipmentTypes.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            dto.Code = entity.Code;
            dto.CategoryCode = category.Code ?? "CAT";
            dto.CategoryName = category.Name;
            dto.AvailableCount = 0;
            dto.TotalCount = 0;

            return Ok(dto);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateEquipmentType(int id, [FromBody] EquipmentTypeDto dto)
        {
            if (!ModelState.IsValid || string.IsNullOrWhiteSpace(dto.Name))
            {
                return BadRequest(new { message = "Tên mẫu thiết bị không được để trống." });
            }

            var entity = await _context.EquipmentTypes.FindAsync(id);
            if (entity == null)
            {
                return NotFound(new { message = "Không tìm thấy mẫu thiết bị." });
            }

            if (!string.IsNullOrWhiteSpace(dto.Code))
            {
                var codeToUse = dto.Code.Trim().ToUpper();
                if (await _context.EquipmentTypes.AnyAsync(t => t.Id != id && t.CategoryId == dto.CategoryId && t.Code.ToUpper() == codeToUse))
                {
                    return BadRequest(new { message = $"Mã mẫu thiết bị '{codeToUse}' đã tồn tại trong danh mục này. Vui lòng chọn mã khác!" });
                }
                entity.Code = codeToUse;
            }

            entity.CategoryId = dto.CategoryId;
            entity.Name = dto.Name.Trim();
            entity.Description = dto.Description?.Trim();
            entity.Image = dto.Image?.Trim();
            entity.Specification = dto.Specification?.Trim();

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã cập nhật thông tin mẫu thiết bị thành công!" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteEquipmentType(int id)
        {
            var entity = await _context.EquipmentTypes
                .Include(t => t.Equipment)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (entity == null)
            {
                return NotFound(new { message = "Không tìm thấy mẫu thiết bị." });
            }

            if (entity.Equipment.Any())
            {
                return BadRequest(new { message = "Không thể xóa mẫu thiết bị đang chứa thiết bị thực tế. Vui lòng xóa các thiết bị thuộc mẫu này trước!" });
            }

            _context.EquipmentTypes.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa mẫu thiết bị thành công!" });
        }
    }
}
