using PRN232.LMS.Repositories.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface ICourseRepository
    {
        IQueryable<Course> GetQueryable();
        Task<Course> GetByIdAsync(int id);
        Task<int> CreateAsync(Course entity);
        Task<int> UpdateAsync(Course entity);
        Task<bool> RemoveAsync(Course entity);
    }
}