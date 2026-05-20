using PRN232.LMS.Repositories.Basic;
using PRN232.LMS.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Interfaces
{
    public interface IStudentRepository
    {
        IQueryable<Student> GetQueryable();
        Task<Student> GetByIdAsync(int id);
        Task<int> CreateAsync(Student entity);
        Task<int> UpdateAsync(Student entity);
        Task<bool> RemoveAsync(Student entity);
    }
}
