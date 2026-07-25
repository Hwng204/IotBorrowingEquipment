using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly IotBorrowingContext _context;

        public CategoriesController(IotBorrowingContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Code = c.Code ?? "CAT",
                    Name = c.Name,
                    Description = c.Description,
                    EquipmentCount = _context.Equipment.Count(e => e.EquipmentType.CategoryId == c.Id)
                })
                .ToArrayAsync();

            return Ok(categories);
        }

        // GET: api/categories/xml-demo (Demo Content Negotiation XML)
        [HttpGet("xml-demo")]
        [Produces("application/xml")]
        public async Task<IActionResult> GetCategoriesXml()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Code = c.Code ?? "CAT",
                    Name = c.Name,
                    Description = c.Description,
                    EquipmentCount = _context.Equipment.Count(e => e.EquipmentType.CategoryId == c.Id)
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/categories/1
        [HttpGet("{id}")]
        [Produces("application/json", "application/xml")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var category = await _context.Categories
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Code = c.Code ?? "CAT",
                    Name = c.Name,
                    Description = c.Description,
                    EquipmentCount = _context.Equipment.Count(e => e.EquipmentType.CategoryId == c.Id)
                })
                .FirstOrDefaultAsync();

            if (category == null) return NotFound();
            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeToUse = !string.IsNullOrWhiteSpace(dto.Code) ? dto.Code.Trim().ToUpper() : "CAT";
            
            // Check trùng mã Code danh mục
            if (await _context.Categories.AnyAsync(c => c.Code.ToUpper() == codeToUse))
            {
                return BadRequest(new { message = $"Mã danh mục '{codeToUse}' đã tồn tại trong hệ thống. Vui lòng đặt mã khác!" });
            }

            var category = new Category
            {
                Code = codeToUse,
                Name = dto.Name.Trim(),
                Description = dto.Description?.Trim()
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            dto.Id = category.Id;
            dto.Code = category.Code;
            dto.EquipmentCount = 0;
            return Ok(dto);
        }

        // PUT: api/categories/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Staff")]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy danh mục yêu cầu." });
            }

            if (!string.IsNullOrWhiteSpace(dto.Code))
            {
                var codeToUse = dto.Code.Trim().ToUpper();
                if (await _context.Categories.AnyAsync(c => c.Id != id && c.Code.ToUpper() == codeToUse))
                {
                    return BadRequest(new { message = $"Mã danh mục '{codeToUse}' đã tồn tại trong hệ thống. Vui lòng đặt mã khác!" });
                }
                category.Code = codeToUse;
            }

            category.Name = dto.Name.Trim();
            category.Description = dto.Description?.Trim();

            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã cập nhật thông tin danh mục thành công!" });
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.EquipmentTypes)
                    .ThenInclude(t => t.Equipment)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy danh mục yêu cầu." });
            }

            if (category.EquipmentTypes.Any(t => t.Equipment.Any()))
            {
                return BadRequest(new { message = "Không thể xóa danh mục đang chứa vật dụng. Vui lòng chuyển hoặc xóa toàn bộ vật dụng thuộc danh mục này trước!" });
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa danh mục thành công!" });
        }
    }
}
