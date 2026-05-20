using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.API.Controllers
{
    [Route("api/subjects")]
    [ApiController]
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        // GET: /api/subjects?search=pro&sort=-credit&page=1&size=10
        [HttpGet]
        public async Task<IActionResult> GetSubjects(
            [FromQuery] string search = "",
            [FromQuery] string sort = "",
            [FromQuery] string fields = "",
            [FromQuery] int page = 1,
            [FromQuery] int size = 10)
        {
            var result = await _subjectService.GetAllSubjectsAsync(search, sort, fields, page, size);

            return Ok(new ApiResponse<PagedResponse<object>>
            {
                Success = true,
                Message = "Lấy danh sách môn học thành công",
                Data = result,
                Errors = null
            });
        }

        // GET: /api/subjects/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSubject(int id)
        {
            var subject = await _subjectService.GetSubjectByIdAsync(id);

            if (subject == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy môn học",
                    Data = null,
                    Errors = new { Id = $"Không tồn tại môn học với ID = {id}" }
                });
            }

            return Ok(new ApiResponse<SubjectResponse>
            {
                Success = true,
                Message = "Lấy thông tin môn học thành công",
                Data = subject,
                Errors = null
            });
        }

        // POST: /api/subjects
        [HttpPost]
        public async Task<IActionResult> CreateSubject([FromBody] SubjectCreateRequest request)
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

            var result = await _subjectService.CreateSubjectAsync(request);

            return CreatedAtAction(nameof(GetSubject), new { id = result.SubjectId }, new ApiResponse<SubjectResponse>
            {
                Success = true,
                Message = "Tạo môn học thành công",
                Data = result
            });
        }

        // PUT: /api/subjects/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSubject(int id, [FromBody] SubjectUpdateRequest request)
        {
            var result = await _subjectService.UpdateSubjectAsync(id, request);
            if (result == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy môn học để cập nhật"
                });
            }

            return Ok(new ApiResponse<SubjectResponse>
            {
                Success = true,
                Message = "Cập nhật thành công",
                Data = result
            });
        }

        // DELETE: /api/subjects/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSubject(int id)
        {
            var isDeleted = await _subjectService.DeleteSubjectAsync(id);
            if (!isDeleted)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Không tìm thấy môn học để xóa"
                });
            }

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Xóa môn học thành công",
                Data = null
            });
        }
    }
}