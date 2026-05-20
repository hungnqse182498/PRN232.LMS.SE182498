using PRN232.LMS.Repositories.Basic;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Models;
using System.Linq;

namespace PRN232.LMS.Repositories.Implements
{
    public class SemesterRepository : GenericRepository<Semester>, ISemesterRepository
    {
        public SemesterRepository(LMSDBContext context) : base(context) { }

        public IQueryable<Semester> GetQueryable()
        {
            return _context.Set<Semester>().AsQueryable();
        }
    }
}