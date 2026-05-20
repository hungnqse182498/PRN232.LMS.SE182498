using PRN232.LMS.Repositories.Basic;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Repositories.Implements
{
    public class StudentRepository : GenericRepository<Student>, IStudentRepository
    {
        public StudentRepository(LMSDBContext context) : base(context) { }

        public IQueryable<Student> GetQueryable()
        {
            return _context.Set<Student>().AsQueryable();
        }
    }
}
