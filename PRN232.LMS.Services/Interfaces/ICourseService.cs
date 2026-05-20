using PRN232.LMS.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResponse<Object>> GetAllCoursesAsync(string search, string sort, string expand, string fields, int page, int pageSize);
        Task<CourseResponse> GetCourseByIdAsync(int id, string expand);
        Task<CourseResponse> CreateCourseAsync(CourseCreateRequest request);
        Task<CourseResponse> UpdateCourseAsync(int id, CourseUpdateRequest request);
        Task<bool> DeleteCourseAsync(int id);
    }
}
