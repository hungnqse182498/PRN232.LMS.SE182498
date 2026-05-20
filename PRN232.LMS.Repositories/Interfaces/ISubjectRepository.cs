using PRN232.LMS.Repositories.Models;
using System.Linq;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface ISubjectRepository
    {
        IQueryable<Subject> GetQueryable();
        Task<Subject> GetByIdAsync(int id);
        Task<int> CreateAsync(Subject entity);
        Task<int> UpdateAsync(Subject entity);
        Task<bool> RemoveAsync(Subject entity);
    }
}