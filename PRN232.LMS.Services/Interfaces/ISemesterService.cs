using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISemesterService
    {
        Task<PagedResponse<object>> GetAllSemestersAsync(string search, string sort, string fields, int page, int size);
        Task<SemesterResponse?> GetSemesterByIdAsync(int id);
        Task<SemesterResponse> CreateSemesterAsync(SemesterCreateRequest request);
        Task<SemesterResponse?> UpdateSemesterAsync(int id, SemesterUpdateRequest request);
        Task<bool> DeleteSemesterAsync(int id);
    }
}