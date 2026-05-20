using PRN232.LMS.Repositories.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface IEnrollmentRepository
    {
        IQueryable<Enrollment> GetQueryable();
        Task<Enrollment> GetByIdAsync(int id);
        Task<int> CreateAsync(Enrollment entity);
        Task<int> UpdateAsync(Enrollment entity);
        Task<bool> RemoveAsync(Enrollment entity);
    }
}
