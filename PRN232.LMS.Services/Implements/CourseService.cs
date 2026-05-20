using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Repositories.Models;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Implements
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _repo;
        public CourseService(ICourseRepository repo) => _repo = repo;

        // 1. GET ALL 
        public async Task<PagedResponse<object>> GetAllCoursesAsync(string search, string sort, string expand, string fields, int page, int size)
        {
            var query = _repo.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(c => c.CourseName.Contains(search));

            int totalItems = await query.CountAsync();

            bool isExpandSemester = !string.IsNullOrWhiteSpace(expand) &&
                                    expand.Split(',').Any(r => r.Trim().Equals("Semester", StringComparison.OrdinalIgnoreCase));

            if (isExpandSemester)
            {
                query = query.Include(c => c.Semester);
            }

            if (!string.IsNullOrWhiteSpace(sort))
            {
                var sortParams = sort.Split(',');
                var sortExpressions = new List<string>();

                foreach (var param in sortParams)
                {
                    var trimmed = param.Trim();
                    bool desc = trimmed.StartsWith("-");
                    var propertyName = desc ? trimmed.Substring(1) : trimmed;

                    propertyName = char.ToUpper(propertyName[0]) + propertyName.Substring(1);

                    sortExpressions.Add($"{propertyName} {(desc ? "DESC" : "ASC")}");
                }

                var orderByString = string.Join(", ", sortExpressions);
                query = DynamicQueryableExtensions.OrderBy(query, orderByString);
            }
            else
            {
                query = query.OrderBy(c => c.CourseId);
            }

            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

            var mappedItems = items.Select(c => new CourseResponse
            {
                CourseId = c.CourseId,
                CourseName = c.CourseName,
                SemesterId = c.SemesterId,

                Semester = isExpandSemester && c.Semester != null ? new SemesterResponse
                {
                    SemesterId = c.Semester.SemesterId,
                    SemesterName = c.Semester.SemesterName,
                    StartDate = c.Semester.StartDate,
                    EndDate = c.Semester.EndDate
                } : null
            }).ToList();

            IEnumerable<object> finalResult = mappedItems;
            if (!string.IsNullOrWhiteSpace(fields))
            {
                var requiredFields = fields.Split(',').Select(f => f.Trim().ToLower()).ToList();
                var selectedList = new List<System.Dynamic.ExpandoObject>();

                foreach (var item in mappedItems)
                {
                    var expando = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;

                    foreach (var prop in item.GetType().GetProperties())
                    {
                        if (requiredFields.Contains(prop.Name.ToLower()))
                        {
                            expando.Add(prop.Name, prop.GetValue(item));
                        }
                    }
                    selectedList.Add((System.Dynamic.ExpandoObject)expando);
                }
                finalResult = selectedList;
            }

            return new PagedResponse<object>
            {
                Items = finalResult,
                Pagination = new PaginationMetadata
                {
                    Page = page,
                    PageSize = size,
                    TotalItems = totalItems
                }
            };
        }

        // 2. GET BY ID (Giữ nguyên)
        public async Task<CourseResponse> GetCourseByIdAsync(int id, string expand)
        {
            var query = _repo.GetQueryable();

            bool isExpandSemester = !string.IsNullOrWhiteSpace(expand) &&
                                    expand.Split(',').Any(r => r.Trim().Equals("Semester", StringComparison.OrdinalIgnoreCase));

            if (isExpandSemester)
            {
                query = query.Include(c => c.Semester);
            }

            var course = await query.FirstOrDefaultAsync(c => c.CourseId == id);
            if (course == null) return null;

            return new CourseResponse
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId,
                Semester = isExpandSemester && course.Semester != null ? new SemesterResponse
                {
                    SemesterId = course.Semester.SemesterId,
                    SemesterName = course.Semester.SemesterName,
                    StartDate = course.Semester.StartDate,
                    EndDate = course.Semester.EndDate
                } : null
            };
        }

        // 3. CREATE (Giữ nguyên)
        public async Task<CourseResponse> CreateCourseAsync(CourseCreateRequest request)
        {
            var newCourse = new Course
            {
                CourseName = request.CourseName,
                SemesterId = request.SemesterId
            };

            await _repo.CreateAsync(newCourse);

            return new CourseResponse
            {
                CourseId = newCourse.CourseId,
                CourseName = newCourse.CourseName,
                SemesterId = newCourse.SemesterId
            };
        }

        // 4. UPDATE (Giữ nguyên)
        public async Task<CourseResponse> UpdateCourseAsync(int id, CourseUpdateRequest request)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null) return null;

            course.CourseName = request.CourseName;
            course.SemesterId = request.SemesterId;

            await _repo.UpdateAsync(course);

            return new CourseResponse
            {
                CourseId = course.CourseId,
                CourseName = course.CourseName,
                SemesterId = course.SemesterId
            };
        }

        // 5. DELETE (Giữ nguyên)
        public async Task<bool> DeleteCourseAsync(int id)
        {
            var course = await _repo.GetByIdAsync(id);
            if (course == null) return false;

            await _repo.RemoveAsync(course);
            return true;
        }
    }
}