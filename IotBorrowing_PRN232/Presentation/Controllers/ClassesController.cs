using IotBorrowing_PRN232.Core.Application.Dtos;
using IotBorrowing_PRN232.Infrastructure.Data;
using IotBorrowingManagement.DTOs.User;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IotBorrowing_PRN232.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClassesController : ControllerBase
    {
        private readonly IotBorrowingContext _context;

        public ClassesController(IotBorrowingContext context)
        {
            _context = context;
        }

        // GET: api/Classes
        [HttpGet]
        public async Task<IActionResult> GetClasses([FromQuery] string? search)
        {
            var query = _context.Classes
                .AsNoTracking()
                .Include(c => c.Teacher)
                .Include(c => c.Students)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(c => c.ClassCode.ToLower().Contains(term) || c.ClassName.ToLower().Contains(term));
            }

            var result = await query.Select(c => new ClassDto
            {
                Id = c.Id,
                ClassCode = c.ClassCode,
                ClassName = c.ClassName,
                TeacherId = c.TeacherId,
                TeacherName = c.Teacher != null ? c.Teacher.FullName : "N/A",
                StudentCount = c.Students.Count,
                Students = c.Students.Select(s => new UserResponseDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    Role = s.Role,
                    CodeIdentify = s.CodeIdentify,
                    Status = s.Status
                }).ToList()
            }).ToListAsync();

            return Ok(result);
        }

        // GET: api/Classes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClassById(int id)
        {
            var c = await _context.Classes
                .AsNoTracking()
                .Include(c => c.Teacher)
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (c == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học." });
            }

            var dto = new ClassDto
            {
                Id = c.Id,
                ClassCode = c.ClassCode,
                ClassName = c.ClassName,
                TeacherId = c.TeacherId,
                TeacherName = c.Teacher != null ? c.Teacher.FullName : "N/A",
                StudentCount = c.Students.Count,
                Students = c.Students.Select(s => new UserResponseDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Email = s.Email,
                    Role = s.Role,
                    CodeIdentify = s.CodeIdentify,
                    Status = s.Status
                }).ToList()
            };

            return Ok(dto);
        }

        // POST: api/Classes
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateClass([FromBody] CreateClassDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var codeToUse = dto.ClassCode.Trim().ToUpper();
            if (await _context.Classes.AnyAsync(c => c.ClassCode.ToUpper() == codeToUse))
            {
                return BadRequest(new { message = $"Mã lớp '{codeToUse}' đã tồn tại trong hệ thống." });
            }

            var teacher = await _context.Users.FindAsync(dto.TeacherId);
            if (teacher == null || teacher.Role != "Teacher")
            {
                return BadRequest(new { message = "Giảng viên phụ trách không hợp lệ." });
            }

            var entity = new Class
            {
                ClassCode = codeToUse,
                ClassName = dto.ClassName.Trim(),
                TeacherId = dto.TeacherId
            };

            _context.Classes.Add(entity);
            await _context.SaveChangesAsync();

            return Ok(new ClassDto
            {
                Id = entity.Id,
                ClassCode = entity.ClassCode,
                ClassName = entity.ClassName,
                TeacherId = entity.TeacherId,
                TeacherName = teacher.FullName,
                StudentCount = 0,
                Students = new List<UserResponseDto>()
            });
        }

        // PUT: api/Classes/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateClass(int id, [FromBody] CreateClassDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var entity = await _context.Classes.FindAsync(id);
            if (entity == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học cần sửa." });
            }

            var codeToUse = dto.ClassCode.Trim().ToUpper();
            if (await _context.Classes.AnyAsync(c => c.Id != id && c.ClassCode.ToUpper() == codeToUse))
            {
                return BadRequest(new { message = $"Mã lớp '{codeToUse}' đã tồn tại trong hệ thống." });
            }

            var teacher = await _context.Users.FindAsync(dto.TeacherId);
            if (teacher == null || teacher.Role != "Teacher")
            {
                return BadRequest(new { message = "Giảng viên phụ trách không hợp lệ." });
            }

            entity.ClassCode = codeToUse;
            entity.ClassName = dto.ClassName.Trim();
            entity.TeacherId = dto.TeacherId;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Cập nhật thông tin lớp học thành công!" });
        }

        // DELETE: api/Classes/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteClass(int id)
        {
            var entity = await _context.Classes
                .Include(c => c.Students)
                .Include(c => c.BorrowRequests)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học cần xóa." });
            }

            if (entity.BorrowRequests.Any())
            {
                return BadRequest(new { message = "Không thể xóa lớp học đã có phiếu mượn thiết bị phát sinh." });
            }

            _context.Classes.Remove(entity);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã xóa lớp học thành công!" });
        }

        // POST: api/Classes/{id}/students
        [HttpPost("{id}/students")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddStudentToClass(int id, [FromBody] AddStudentToClassDto dto)
        {
            var entity = await _context.Classes
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học." });
            }

            var student = await _context.Users.FindAsync(dto.StudentId);
            if (student == null || student.Role != "User")
            {
                return BadRequest(new { message = "Sinh viên không hợp lệ." });
            }

            if (entity.Students.Any(s => s.Id == dto.StudentId))
            {
                return BadRequest(new { message = $"Sinh viên '{student.FullName}' đã có trong lớp học này." });
            }

            entity.Students.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã thêm sinh viên {student.FullName} ({student.CodeIdentify}) vào lớp {entity.ClassName} thành công!" });
        }

        // DELETE: api/Classes/{id}/students/{studentId}
        [HttpDelete("{id}/students/{studentId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveStudentFromClass(int id, int studentId)
        {
            var entity = await _context.Classes
                .Include(c => c.Students)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (entity == null)
            {
                return NotFound(new { message = "Không tìm thấy lớp học." });
            }

            var student = entity.Students.FirstOrDefault(s => s.Id == studentId);
            if (student == null)
            {
                return NotFound(new { message = "Sinh viên không có trong lớp học này." });
            }

            entity.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Đã xóa sinh viên {student.FullName} ra khỏi lớp học thành công!" });
        }
    }
}
