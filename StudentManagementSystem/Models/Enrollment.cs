using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Status { get; set; } = "Active";
        public decimal? FinalGrade { get; set; }
        public string Remarks { get; set; } = string.Empty;

        // Navigation properties (for display)
        public string StudentNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;

        public Enrollment()
        {
            EnrollmentDate = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{StudentName} - {ClassName}";
        }
    }



}
