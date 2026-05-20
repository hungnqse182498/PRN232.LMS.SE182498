using PRN232.LMS.Repositories.Basic;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Models;
using System.Linq;

namespace PRN232.LMS.Repositories.Implements
{
    public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
    {
        public EnrollmentRepository(LMSDBContext context) : base(context) { }

        public IQueryable<Enrollment> GetQueryable()
        {
            return _context.Set<Enrollment>().AsQueryable();
        }
    }
}