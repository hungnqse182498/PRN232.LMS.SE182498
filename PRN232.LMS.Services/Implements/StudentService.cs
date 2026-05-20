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
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        // 1. GET ALL 
        public async Task<PagedResponse<object>> GetAllStudentsAsync(string search, string sort, string fields, int page, int size)
        {
            var query = _repo.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.FullName.Contains(search) || s.Email.Contains(search));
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
                query = query.OrderBy(orderByString);
            }
            else
            {
                query = query.OrderBy(s => s.StudentId);
            }

            int totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

            var mappedItems = items.Select(s => new StudentResponse
            {
                StudentId = s.StudentId,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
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

        // 2. GET BY ID
        public async Task<StudentResponse> GetStudentByIdAsync(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student == null) return null;

            return new StudentResponse
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            };
        }

        // 3. CREATE
        public async Task<StudentResponse> CreateStudentAsync(StudentCreateRequest request)
        {
            var newStudent = new Student
            {
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth
            };

            await _repo.CreateAsync(newStudent);

            return new StudentResponse
            {
                StudentId = newStudent.StudentId,
                FullName = newStudent.FullName,
                Email = newStudent.Email,
                DateOfBirth = newStudent.DateOfBirth
            };
        }

        // 4. UPDATE
        public async Task<StudentResponse> UpdateStudentAsync(int id, StudentUpdateRequest request)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student == null) return null;

            student.FullName = request.FullName;
            student.Email = request.Email;
            student.DateOfBirth = request.DateOfBirth;

            await _repo.UpdateAsync(student);

            return new StudentResponse
            {
                StudentId = student.StudentId,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            };
        }

        // 5. DELETE
        public async Task<bool> DeleteStudentAsync(int id)
        {
            var student = await _repo.GetByIdAsync(id);
            if (student == null) return false;

            await _repo.RemoveAsync(student);
            return true;
        }
    }
}