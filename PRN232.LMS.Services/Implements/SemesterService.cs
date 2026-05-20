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
    public class SemesterService : ISemesterService
    {
        private readonly ISemesterRepository _repo;

        public SemesterService(ISemesterRepository repo)
        {
            _repo = repo;
        }

        // 1. GET ALL (Đã đổi sang kiểu trả về PagedResponse<object> và thêm parameter string fields)
        public async Task<PagedResponse<object>> GetAllSemestersAsync(string search, string sort, string fields, int page, int size)
        {
            var query = _repo.GetQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.SemesterName.Contains(search));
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
                query = query.OrderBy(s => s.SemesterId);
            }

            int totalItems = await query.CountAsync();
            var items = await query.Skip((page - 1) * size).Take(size).ToListAsync();

            var mappedItems = items.Select(s => new SemesterResponse
            {
                SemesterId = s.SemesterId,
                SemesterName = s.SemesterName,
                StartDate = s.StartDate,
                EndDate = s.EndDate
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
        public async Task<SemesterResponse> GetSemesterByIdAsync(int id)
        {
            var semester = await _repo.GetByIdAsync(id);
            if (semester == null) return null;

            return new SemesterResponse
            {
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate
            };
        }

        // 3. CREATE
        public async Task<SemesterResponse> CreateSemesterAsync(SemesterCreateRequest request)
        {
            var newSemester = new Semester
            {
                SemesterName = request.SemesterName,
                StartDate = request.StartDate,
                EndDate = request.EndDate
            };

            await _repo.CreateAsync(newSemester);

            return new SemesterResponse
            {
                SemesterId = newSemester.SemesterId,
                SemesterName = newSemester.SemesterName,
                StartDate = newSemester.StartDate,
                EndDate = newSemester.EndDate
            };
        }

        // 4. UPDATE
        public async Task<SemesterResponse> UpdateSemesterAsync(int id, SemesterUpdateRequest request)
        {
            var semester = await _repo.GetByIdAsync(id);
            if (semester == null) return null;

            semester.SemesterName = request.SemesterName;
            semester.StartDate = request.StartDate;
            semester.EndDate = request.EndDate;

            await _repo.UpdateAsync(semester);

            return new SemesterResponse
            {
                SemesterId = semester.SemesterId,
                SemesterName = semester.SemesterName,
                StartDate = semester.StartDate,
                EndDate = semester.EndDate
            };
        }

        // 5. DELETE
        public async Task<bool> DeleteSemesterAsync(int id)
        {
            var semester = await _repo.GetByIdAsync(id);
            if (semester == null) return false;

            await _repo.RemoveAsync(semester);
            return true;
        }
    }
}