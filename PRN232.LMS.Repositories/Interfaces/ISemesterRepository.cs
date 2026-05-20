using PRN232.LMS.Repositories.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface ISemesterRepository
    {
        IQueryable<Semester> GetQueryable();
        Task<Semester> GetByIdAsync(int id);
        Task<int> CreateAsync(Semester entity);
        Task<int> UpdateAsync(Semester entity);
        Task<bool> RemoveAsync(Semester entity);
    }
}