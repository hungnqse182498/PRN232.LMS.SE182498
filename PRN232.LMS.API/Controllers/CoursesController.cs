using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // 1. GET ALL: api/courses?search=...&sort=...&expand=...&page=1&size=10
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] string search = "",
            [FromQuery] string sort = "",
            [FromQuery] string expand = "",
            [FromQuery] string fields = "",
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            // Ép phân trang không được âm hoặc bằng 0
            if (page < 1) page = 1;
            if (size < 1) size = 10;

            var result = await _courseService.GetAllCoursesAsync(search, sort, expand, fields, page, size);

            return Ok(new
            {
                success = true,
                message = "Lấy danh sách lớp học thành công",
                data = result.Items,
                pagination = result.Pagination
            });
        }

        // 2. GET BY ID: api/courses/5?expand=Semester
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromQuery] string expand = "")
        {
            var result = await _courseService.GetCourseByIdAsync(id, expand);
            if (result == null)
            {
                return NotFound(new { success = false, message = $"Không tìm thấy lớp học với Id = {id}" });
            }

            return Ok(new { success = true, message = "Lấy chi tiết lớp học thành công", data = result });
        }

        // 3. CREATE: api/courses
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseCreateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ", errors = ModelState });

            var result = await _courseService.CreateCourseAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.CourseId }, new { success = true, message = "Tạo mới lớp học thành công", data = result });
        }

        // 4. UPDATE: api/courses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseUpdateRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { success = false, message = "Dữ liệu không hợp lệ", errors = ModelState });

            var result = await _courseService.UpdateCourseAsync(id, request);
            if (result == null)
            {
                return NotFound(new { success = false, message = $"Không tìm thấy lớp học với Id = {id} để cập nhật" });
            }

            return Ok(new { success = true, message = "Cập nhật lớp học thành công", data = result });
        }

        // 5. DELETE: api/courses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _courseService.DeleteCourseAsync(id);
            if (!isDeleted)
            {
                return NotFound(new { success = false, message = $"Không tìm thấy lớp học với Id = {id} để xóa" });
            }

            return Ok(new { success = true, message = "Xóa lớp học thành công" });
        }
    }
}