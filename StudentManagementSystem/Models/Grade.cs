using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem.Models
{
    public class Grade
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public string GradeType { get; set; } = "Quiz";
        public string GradeName { get; set; } = string.Empty;
        public decimal Score { get; set; }
        public decimal MaxScore { get; set; }
        public decimal Weight { get; set; }
        public DateTime GradeDate { get; set; }
        public string Remarks { get; set; } = string.Empty;

        // Navigation properties
        public string StudentNumber { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public string ClassCode { get; set; } = string.Empty;
        public string ClassName { get; set; } = string.Empty;

        public Grade()
        {
            MaxScore = 100;
            GradeDate = DateTime.Today;
        }

        public decimal Percentage => MaxScore > 0 ? (Score / MaxScore) * 100 : 0;
        public decimal WeightedScore => (Score / MaxScore) * Weight;

        public override string ToString()
        {
            return $"{GradeName} - {Score}/{MaxScore}";
        }
    }
    public class AttendanceSummary
    {
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public int ClassId { get; set; }
        public string ClassCode { get; set; }
        public string ClassName { get; set; }
        public int TotalSessions { get; set; }
        public int PresentCount { get; set; }
        public int AbsentCount { get; set; }
        public int LateCount { get; set; }
        public decimal AttendancePercentage { get; set; }
    }

    /// <summary>
    /// Grade summary for a student in a class
    /// </summary>
    public class GradeSummary
    {
        public int StudentId { get; set; }
        public string StudentNumber { get; set; }
        public string StudentName { get; set; }
        public int ClassId { get; set; }
        public string ClassCode { get; set; }
        public string ClassName { get; set; }
        public decimal TotalWeightedScore { get; set; }
        public decimal TotalWeight { get; set; }
        public decimal AverageScore { get; set; }
        public int TotalGrades { get; set; }
        public int FinalGrade { get; internal set; }
        public int? EnrollmentId { get; internal set; }
    }
}

