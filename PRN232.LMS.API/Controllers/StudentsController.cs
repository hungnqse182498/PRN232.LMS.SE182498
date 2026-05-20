using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;

namespace PRN232.LMS.API.Controllers
{
    [Route("api/students")] 
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: /api/students?search=nguyen&sort=-dateOfBirth&page=1&size=10
        [HttpGet]
        public async Task<IActionResult> GetStudents(
            [FromQuery] string search = "",
            [FromQuery] string sort = "",
            [FromQuery] string fields = "",
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var result = await _studentService.GetAllStudentsAsync(search, sort, fields, page, size);

            return Ok(new ApiResponse<PagedResponse<object>>
            {
                Success = true,
                Message = "Lấy danh sách sinh viên thành công",
                Data = result,
                Errors = null
            });
        }

        // GET: /api/students/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _studentService.GetStudentByIdAsync(id);

            if (student == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy sinh viên",
                    Data = null,
                    Errors = new { Id = $"Không tồn tại sinh viên với ID = {id}" }
                });
            }

            return Ok(new ApiResponse<StudentResponse>
            {
                Success = true,
                Message = "Lấy thông tin sinh viên thành công",
                Data = student,
                Errors = null
            });
        }

        // POST: /api/students
        [HttpPost]
        public async Task<IActionResult> CreateStudent([FromBody] StudentCreateRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Dữ liệu đầu vào không hợp lệ",
                    Errors = ModelState
                });
            }

            var result = await _studentService.CreateStudentAsync(request);

            return CreatedAtAction(nameof(GetStudent), new { id = result.StudentId }, new ApiResponse<StudentResponse>
            {
                Success = true,
                Message = "Tạo sinh viên thành công",
                Data = result
            });
        }

        // PUT: /api/students/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentUpdateRequest request)
        {
            var result = await _studentService.UpdateStudentAsync(id, request);
            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy sinh viên để cập nhật"
                });
            }

            return Ok(new ApiResponse<StudentResponse>
            {
                Success = true,
                Message = "Cập nhật thành công",
                Data = result
            });
        }

        // DELETE: /api/students/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var isDeleted = await _studentService.DeleteStudentAsync(id);
            if (!isDeleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy sinh viên để xóa"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Xóa sinh viên thành công",
                Data = null
            });
        }
    }
}