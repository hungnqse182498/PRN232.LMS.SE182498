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
    public class SubjectService : ISubjectService
    {
        private readonly ISubjectRepository _repo;

        public SubjectService(ISubjectRepository repo)
        {
            _repo = repo;
        }

        // 1. GET ALL
        public async Task<PagedResponse<object>> GetAllSubjectsAsync(string search, string sort, string fields, int page, int size)
        {
            var query = _repo.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.SubjectName.Contains(search) || s.SubjectCode.Contains(search));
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
                query = query.OrderBy(s => s.SubjectId);
            }

            int totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

            var mappedItems = items.Select(s => new SubjectResponse
            {
                SubjectId = s.SubjectId,
                SubjectCode = s.SubjectCode,
                SubjectName = s.SubjectName,
                Credit = s.Credit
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
        public async Task<SubjectResponse> GetSubjectByIdAsync(int id)
        {
            var subject = await _repo.GetByIdAsync(id);
            if (subject == null) return null;

            return new SubjectResponse
            {
                SubjectId = subject.SubjectId,
                SubjectCode = subject.SubjectCode,
                SubjectName = subject.SubjectName,
                Credit = subject.Credit
            };
        }

        // 3. CREATE
        public async Task<SubjectResponse> CreateSubjectAsync(SubjectCreateRequest request)
        {
            var newSubject = new Subject
            {
                SubjectCode = request.SubjectCode,
                SubjectName = request.SubjectName,
                Credit = request.Credit
            };

            await _repo.CreateAsync(newSubject);

            return new SubjectResponse
            {
                SubjectId = newSubject.SubjectId,
                SubjectCode = newSubject.SubjectCode,
                SubjectName = newSubject.SubjectName,
                Credit = newSubject.Credit
            };
        }

        // 4. UPDATE
        public async Task<SubjectResponse> UpdateSubjectAsync(int id, SubjectUpdateRequest request)
        {
            var subject = await _repo.GetByIdAsync(id);
            if (subject == null) return null;

            subject.SubjectCode = request.SubjectCode;
            subject.SubjectName = request.SubjectName;
            subject.Credit = request.Credit;

            await _repo.UpdateAsync(subject);

            return new SubjectResponse
            {
                SubjectId = subject.SubjectId,
                SubjectCode = subject.SubjectCode,
                SubjectName = subject.SubjectName,
                Credit = subject.Credit
            };
        }

        // 5. DELETE
        public async Task<bool> DeleteSubjectAsync(int id)
        {
            var subject = await _repo.GetByIdAsync(id);
            if (subject == null) return false;

            await _repo.RemoveAsync(subject);
            return true;
        }
    }
}