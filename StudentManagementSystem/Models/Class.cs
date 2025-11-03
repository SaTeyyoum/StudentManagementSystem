using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Class
    {
        public int Id { get; set; }
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public string Schedule { get; set; } = string.Empty;
        public string Room { get; set; } = string.Empty;
        public int MaxStudents { get; set; }
        public string Semester { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public int EnrolledCount { get; set; }

        public Class()
        {
            MaxStudents = 30;
            Semester = "1st Semester";
            AcademicYear = DateTime.Now.Year.ToString();
            IsActive = true;
            EnrolledCount = 0;
        }

        public int AvailableSlots => MaxStudents - EnrolledCount;
        public bool IsFull => EnrolledCount >= MaxStudents;

        public override string ToString()
        {
            return $"{ClassCode} - {ClassName}";
        }
    }
}
