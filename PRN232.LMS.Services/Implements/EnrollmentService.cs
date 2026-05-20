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
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _repo;
        public EnrollmentService(IEnrollmentRepository repo) => _repo = repo;

        public async Task<PagedResponse<object>> GetAllEnrollmentsAsync(string search, string sort, string expand, string fields, int page, int size)
        {
            var query = _repo.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
                query = query.Where(e => e.Status.Contains(search));

            int totalItems = await query.CountAsync();

            bool isExpandStudent = !string.IsNullOrWhiteSpace(expand) && expand.Split(',').Any(r => r.Trim().Equals("Student", StringComparison.OrdinalIgnoreCase));
            bool isExpandCourse = !string.IsNullOrWhiteSpace(expand) && expand.Split(',').Any(r => r.Trim().Equals("Course", StringComparison.OrdinalIgnoreCase));

            if (isExpandStudent) query = query.Include(e => e.Student);
            if (isExpandCourse) query = query.Include(e => e.Course).ThenInclude(c => c.Semester);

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
                query = DynamicQueryableExtensions.OrderBy(query, string.Join(", ", sortExpressions));
            }
            else
            {
                query = query.OrderBy(e => e.EnrollmentId);
            }

            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

            var mappedItems = items.Select(e => new EnrollmentResponse
            {
                EnrollmentId = e.EnrollmentId,
                StudentId = e.StudentId,
                CourseId = e.CourseId,
                EnrollDate = e.EnrollDate,
                Status = e.Status,
                Student = isExpandStudent && e.Student != null ? new StudentResponse { StudentId = e.Student.StudentId, FullName = e.Student.FullName, Email = e.Student.Email, DateOfBirth = e.Student.DateOfBirth } : null,
                Course = isExpandCourse && e.Course != null ? new CourseResponse { CourseId = e.Course.CourseId, CourseName = e.Course.CourseName, SemesterId = e.Course.SemesterId } : null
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
                    TotalItems = totalItems,
                }
            };
        }

        // 2. GET BY ID
        public async Task<EnrollmentResponse> GetEnrollmentByIdAsync(int id, string expand)
        {
            var query = _repo.GetQueryable();

            bool isExpandStudent = !string.IsNullOrWhiteSpace(expand) &&
                                   expand.Split(',').Any(r => r.Trim().Equals("Student", StringComparison.OrdinalIgnoreCase));

            bool isExpandCourse = !string.IsNullOrWhiteSpace(expand) &&
                                  expand.Split(',').Any(r => r.Trim().Equals("Course", StringComparison.OrdinalIgnoreCase));

            if (isExpandStudent)
            {
                query = query.Include(e => e.Student);
            }

            if (isExpandCourse)
            {
                query = query.Include(e => e.Course).ThenInclude(c => c.Semester);
            }

            var enrollment = await query.FirstOrDefaultAsync(e => e.EnrollmentId == id);
            if (enrollment == null) return null;

            return new EnrollmentResponse
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Status = enrollment.Status,

                Student = isExpandStudent && enrollment.Student != null ? new StudentResponse
                {
                    StudentId = enrollment.Student.StudentId,
                    FullName = enrollment.Student.FullName,
                    Email = enrollment.Student.Email,
                    DateOfBirth = enrollment.Student.DateOfBirth
                } : null,

                Course = isExpandCourse && enrollment.Course != null ? new CourseResponse
                {
                    CourseId = enrollment.Course.CourseId,
                    CourseName = enrollment.Course.CourseName,
                    SemesterId = enrollment.Course.SemesterId,
                    Semester = enrollment.Course.Semester != null ? new SemesterResponse
                    {
                        SemesterId = enrollment.Course.Semester.SemesterId,
                        SemesterName = enrollment.Course.Semester.SemesterName,
                        StartDate = enrollment.Course.Semester.StartDate,
                        EndDate = enrollment.Course.Semester.EndDate
                    } : null
                } : null
            };
        }

        // 3. CREATE
        public async Task<EnrollmentResponse> CreateEnrollmentAsync(EnrollmentCreateRequest request)
        {
            var newEnrollment = new Enrollment
            {
                StudentId = request.StudentId,
                CourseId = request.CourseId,
                EnrollDate = request.EnrollDate ?? DateTime.Now,
                Status = request.Status
            };

            await _repo.CreateAsync(newEnrollment);

            return new EnrollmentResponse
            {
                EnrollmentId = newEnrollment.EnrollmentId,
                StudentId = newEnrollment.StudentId,
                CourseId = newEnrollment.CourseId,
                EnrollDate = newEnrollment.EnrollDate,
                Status = newEnrollment.Status
            };
        }

        // 4. UPDATE
        public async Task<EnrollmentResponse> UpdateEnrollmentAsync(int id, EnrollmentUpdateRequest request)
        {
            var enrollment = await _repo.GetByIdAsync(id);
            if (enrollment == null) return null;

            enrollment.StudentId = request.StudentId;
            enrollment.CourseId = request.CourseId;
            enrollment.EnrollDate = request.EnrollDate;
            enrollment.Status = request.Status;

            await _repo.UpdateAsync(enrollment);

            return new EnrollmentResponse
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,
                Status = enrollment.Status
            };
        }

        // 5. DELETE
        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            var enrollment = await _repo.GetByIdAsync(id);
            if (enrollment == null) return false;

            await _repo.RemoveAsync(enrollment);
            return true;
        }
    }
}