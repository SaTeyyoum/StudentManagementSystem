using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Attendance
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public string Status { get; set; } = "Present";
        public string Remarks { get; set; } = string.Empty;

        // Navigation properties
        public string StudentNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;

        public Attendance()
        {
            AttendanceDate = DateTime.Today;
        }

        public override string ToString()
        {
            return $"{StudentName} - {AttendanceDate:yyyy-MM-dd} - {Status}";
        }
    }
}
