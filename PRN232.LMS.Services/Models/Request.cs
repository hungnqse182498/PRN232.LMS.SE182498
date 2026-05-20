using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRN232.LMS.Services.Models
{
    public class SubjectCreateRequest
    {
        [Required(ErrorMessage = "Mã môn học không được để trống")]
        [StringLength(20, ErrorMessage = "Mã môn học không được quá 20 ký tự")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên môn học không được để trống")]
        [StringLength(100, ErrorMessage = "Tên môn học không được quá 100 ký tự")]
        public string SubjectName { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Số tín chỉ phải nằm trong khoảng từ 1 đến 10")]
        public int? Credit { get; set; }
    }

    public class SubjectUpdateRequest
    {
        [Required(ErrorMessage = "Mã môn học không được để trống")]
        [StringLength(20, ErrorMessage = "Mã môn học không được quá 20 ký tự")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tên môn học không được để trống")]
        [StringLength(100, ErrorMessage = "Tên môn học không được quá 100 ký tự")]
        public string SubjectName { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Số tín chỉ phải nằm trong khoảng từ 1 đến 10")]
        public int? Credit { get; set; }
    }

    public class CourseCreateRequest
    {
        [Required(ErrorMessage = "Tên khóa học không được để trống")]
        [StringLength(100, ErrorMessage = "Tên khóa học tối đa 100 ký tự")]
        public string CourseName { get; set; }

        public int? SemesterId { get; set; }
    }

    public class CourseUpdateRequest
    {
        [Required(ErrorMessage = "Tên khóa học không được để trống")]
        [StringLength(100, ErrorMessage = "Tên khóa học tối đa 100 ký tự")]
        public string CourseName { get; set; }

        public int? SemesterId { get; set; }
    }

    public class EnrollmentCreateRequest
    {
        [Required(ErrorMessage = "StudentId không được để trống")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "CourseId không được để trống")]
        public int? CourseId { get; set; }

        public DateTime? EnrollDate { get; set; }

        [StringLength(50, ErrorMessage = "Trạng thái tối đa 50 ký tự")]
        public string Status { get; set; }
    }

    public class EnrollmentUpdateRequest
    {
        [Required(ErrorMessage = "StudentId không được để trống")]
        public int? StudentId { get; set; }

        [Required(ErrorMessage = "CourseId không được để trống")]
        public int? CourseId { get; set; }

        public DateTime? EnrollDate { get; set; }

        [StringLength(50, ErrorMessage = "Trạng thái tối đa 50 ký tự")]
        public string Status { get; set; }
    }

    public class SemesterCreateRequest
    {
        [Required(ErrorMessage = "Tên học kỳ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên học kỳ tối đa 100 ký tự")]
        public string SemesterName { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class SemesterUpdateRequest
    {
        [Required(ErrorMessage = "Tên học kỳ không được để trống")]
        [StringLength(100, ErrorMessage = "Tên học kỳ tối đa 100 ký tự")]
        public string SemesterName { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class StudentCreateRequest
    {
        [Required(ErrorMessage = "Họ và tên không được để trống")]
        [StringLength(100, ErrorMessage = "Họ và tên không được vượt quá 100 ký tự")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }

    public class StudentUpdateRequest
    {
        [Required(ErrorMessage = "Họ và tên không được để trống")]
        [StringLength(100, ErrorMessage = "Họ và tên không được vượt quá 100 ký tự")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
        public string Email { get; set; }

        public DateTime? DateOfBirth { get; set; }
    }
}
