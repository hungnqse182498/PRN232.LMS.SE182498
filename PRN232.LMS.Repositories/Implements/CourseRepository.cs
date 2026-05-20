using PRN232.LMS.Repositories.Basic;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Models;
using System.Linq;

namespace PRN232.LMS.Repositories.Implements
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(LMSDBContext context) : base(context) { }

        public IQueryable<Course> GetQueryable()
        {
            return _context.Set<Course>().AsQueryable();
        }
    }
}