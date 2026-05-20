using System;
using System.Collections.Generic;

namespace PRN232.LMS.Services.Models
{
    public class SubjectResponse
    {
        public int SubjectId { get; set; }
        public string SubjectCode { get; set; }
        public string SubjectName { get; set; }
        public int? Credit { get; set; }
    }

    public class SemesterResponse
    {
        public int SemesterId { get; set; }
        public string SemesterName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class CourseResponse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public int? SemesterId { get; set; }
        public SemesterResponse? Semester { get; set; }
    }

    public class StudentResponse
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }

    public class EnrollmentResponse
    {
        public int EnrollmentId { get; set; }
        public int? StudentId { get; set; }
        public int? CourseId { get; set; }
        public DateTime? EnrollDate { get; set; }
        public string Status { get; set; }
        public CourseResponse? Course { get; set; }
        public StudentResponse? Student { get; set; }
    }
}