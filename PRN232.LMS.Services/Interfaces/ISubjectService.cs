using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<PagedResponse<object>> GetAllSubjectsAsync(string search, string sort, string fields, int page, int size);
        Task<SubjectResponse> GetSubjectByIdAsync(int id);
        Task<SubjectResponse> CreateSubjectAsync(SubjectCreateRequest request);
        Task<SubjectResponse> UpdateSubjectAsync(int id, SubjectUpdateRequest request);
        Task<bool> DeleteSubjectAsync(int id);
    }
}