using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System.Collections.Generic;
using static StudentManagementSystem.Models.Attendance;
using static StudentManagementSystem.Models.Grade;

namespace StudentManagementSystem.BLL
{
    public class AttendanceBLL
    {
        private readonly AttendanceDAL _attendanceDAL;

        public AttendanceBLL()
        {
            _attendanceDAL = new AttendanceDAL();
        }

        public bool MarkAttendance(Attendance attendance, out string message)
        {
            return _attendanceDAL.MarkAttendance(attendance, out message);
        }

        public bool SaveAttendanceBatch(List<Attendance> attendanceList, out string message)
        {
            message = string.Empty;
            int successCount = 0;

            foreach (var attendance in attendanceList)
            {
                if (_attendanceDAL.MarkAttendance(attendance, out string error))
                {
                    successCount++;
                }
            }

            if (successCount == attendanceList.Count)
            {
                message = $"Attendance saved successfully for {successCount} students!";
                return true;
            }
            else
            {
                message = $"Saved {successCount} of {attendanceList.Count} records.";
                return false;
            }
        }

        public List<Attendance> GetAttendanceByClassAndDate(int classId, System.DateTime date, out string message)
        {
            return _attendanceDAL.GetAttendanceByClassAndDate(classId, date, out message);
        }

        public List<AttendanceSummary> GetAttendanceSummaryByClass(int classId, out string message)
        {
            return _attendanceDAL.GetAttendanceSummaryByClass(classId, out message);
        }
    }
}