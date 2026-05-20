using PRN232.LMS.Services.Models;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<PagedResponse<object>> GetAllEnrollmentsAsync(string search, string sort, string expand, string fields, int page, int size);
        Task<EnrollmentResponse> GetEnrollmentByIdAsync(int id, string expand);
        Task<EnrollmentResponse> CreateEnrollmentAsync(EnrollmentCreateRequest request);
        Task<EnrollmentResponse> UpdateEnrollmentAsync(int id, EnrollmentUpdateRequest request);
        Task<bool> DeleteEnrollmentAsync(int id);
    }
}