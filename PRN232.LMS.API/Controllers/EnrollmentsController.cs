using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.API.Controllers
{
    [Route("api/enrollments")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // 1. GET ALL: /api/enrollments?search=Active&sort=-enrollDate&expand=student,course&fields=enrollmentId,status&page=1&size=10
        [HttpGet]
        public async Task<IActionResult> GetEnrollments(
            [FromQuery] string search = "",
            [FromQuery] string sort = "",
            [FromQuery] string expand = "",
            [FromQuery] string fields = "",
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var result = await _enrollmentService.GetAllEnrollmentsAsync(search, sort, expand, fields, page, size);

            return Ok(new ApiResponse<PagedResponse<object>>
            {
                Success = true,
                Message = "Lấy danh sách đăng ký học thành công",
                Data = result,
                Errors = null
            });
        }

        // 2. GET BY ID: /api/enrollments/5?expand=student,course
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEnrollment(int id, [FromQuery] string expand = "")
        {
            var enrollment = await _enrollmentService.GetEnrollmentByIdAsync(id, expand);

            if (enrollment == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy thông tin đăng ký",
                    Data = null,
                    Errors = new { Id = $"Không tồn tại bản ghi với ID = {id}" }
                });
            }

            return Ok(new ApiResponse<EnrollmentResponse>
            {
                Success = true,
                Message = "Lấy thông tin đăng ký thành công",
                Data = enrollment,
                Errors = null
            });
        }

        // 3. POST: /api/enrollments
        [HttpPost]
        public async Task<IActionResult> CreateEnrollment([FromBody] EnrollmentCreateRequest request)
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

            var result = await _enrollmentService.CreateEnrollmentAsync(request);

            return CreatedAtAction(nameof(GetEnrollment), new { id = result.EnrollmentId }, new ApiResponse<EnrollmentResponse>
            {
                Success = true,
                Message = "Tạo thông tin đăng ký thành công",
                Data = result,
                Errors = null
            });
        }

        // 4. PUT: /api/enrollments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEnrollment(int id, [FromBody] EnrollmentUpdateRequest request)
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

            var result = await _enrollmentService.UpdateEnrollmentAsync(id, request);
            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy thông tin đăng ký để cập nhật",
                    Data = null,
                    Errors = new { Id = $"Không tồn tại bản ghi với ID = {id}" }
                });
            }

            return Ok(new ApiResponse<EnrollmentResponse>
            {
                Success = true,
                Message = "Cập nhật thông tin đăng ký thành công",
                Data = result,
                Errors = null
            });
        }

        // 5. DELETE: /api/enrollments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var isDeleted = await _enrollmentService.DeleteEnrollmentAsync(id);
            if (!isDeleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy bản ghi để xóa",
                    Data = null,
                    Errors = new { Id = $"Không tồn tại bản ghi với ID = {id}" }
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Xóa thông tin đăng ký thành công",
                Data = null,
                Errors = null
            });
        }
    }
}