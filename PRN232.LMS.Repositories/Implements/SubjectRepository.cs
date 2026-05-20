using PRN232.LMS.Repositories.Basic;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Models;
using System.Linq;

namespace PRN232.LMS.Repositories.Implements
{
    public class SubjectRepository : GenericRepository<Subject>, ISubjectRepository
    {
        public SubjectRepository(LMSDBContext context) : base(context) { }

        public IQueryable<Subject> GetQueryable()
        {
            return _context.Set<Subject>().AsQueryable();
        }
    }
}