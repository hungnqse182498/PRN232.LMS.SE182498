using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedResponse<object>> GetAllStudentsAsync(string search, string sort, string fields, int page, int size);
        Task<StudentResponse> GetStudentByIdAsync(int id);
        Task<StudentResponse> CreateStudentAsync(StudentCreateRequest request);
        Task<StudentResponse> UpdateStudentAsync(int id, StudentUpdateRequest request);
        Task<bool> DeleteStudentAsync(int id);
    }
}