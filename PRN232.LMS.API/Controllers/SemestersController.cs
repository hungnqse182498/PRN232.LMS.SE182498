using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.API.Controllers
{
    [Route("api/semesters")]
    [ApiController]
    public class SemestersController : ControllerBase
    {
        private readonly ISemesterService _semesterService;

        public SemestersController(ISemesterService semesterService)
        {
            _semesterService = semesterService;
        }

        // GET: /api/semesters?search=fall&sort=-startDate&page=1&size=10
        [HttpGet]
        public async Task<IActionResult> GetSemesters(
            [FromQuery] string search = "",
            [FromQuery] string sort = "",
            [FromQuery] string fields = "",
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var result = await _semesterService.GetAllSemestersAsync(search, sort, fields, page, size);

            return Ok(new ApiResponse<PagedResponse<object>>
            {
                Success = true,
                Message = "Lấy danh sách học kỳ thành công",
                Data = result,
                Errors = null
            });
        }

        // GET: /api/semesters/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSemester(int id)
        {
            var semester = await _semesterService.GetSemesterByIdAsync(id);

            if (semester == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy học kỳ",
                    Data = null,
                    Errors = new { Id = $"Không tồn tại học kỳ với ID = {id}" }
                });
            }

            return Ok(new ApiResponse<SemesterResponse>
            {
                Success = true,
                Message = "Lấy thông tin học kỳ thành công",
                Data = semester,
                Errors = null
            });
        }

        // POST: /api/semesters
        [HttpPost]
        public async Task<IActionResult> CreateSemester([FromBody] SemesterCreateRequest request)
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

            var result = await _semesterService.CreateSemesterAsync(request);

            return CreatedAtAction(nameof(GetSemester), new { id = result.SemesterId }, new ApiResponse<SemesterResponse>
            {
                Success = true,
                Message = "Tạo học kỳ thành công",
                Data = result
            });
        }

        // PUT: /api/semesters/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSemester(int id, [FromBody] SemesterUpdateRequest request)
        {
            var result = await _semesterService.UpdateSemesterAsync(id, request);
            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy học kỳ để cập nhật"
                });
            }

            return Ok(new ApiResponse<SemesterResponse>
            {
                Success = true,
                Message = "Cập nhật thành công",
                Data = result
            });
        }

        // DELETE: /api/semesters/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSemester(int id)
        {
            var isDeleted = await _semesterService.DeleteSemesterAsync(id);
            if (!isDeleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy học kỳ để xóa"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Xóa học kỳ thành công",
                Data = null
            });
        }
    }
}