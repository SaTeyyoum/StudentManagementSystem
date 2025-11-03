using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using static StudentManagementSystem.Models.Attendance;
using static StudentManagementSystem.Models.Grade;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for Attendance operations
    /// </summary>
    public class AttendanceDAL
    {
        /// <summary>
        /// Marks attendance for a student
        /// </summary>
        public bool MarkAttendance(Attendance attendance, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Check if attendance already exists for this date
                    string checkQuery = @"SELECT id FROM attendance 
                                        WHERE student_id = @studentId 
                                        AND class_id = @classId 
                                        AND attendance_date = @attendanceDate";

                    int existingId = 0;
                    using (var checkCmd = new MySqlCommand(checkQuery, connection))
                    {
                        checkCmd.Parameters.AddWithValue("@studentId", attendance.StudentId);
                        checkCmd.Parameters.AddWithValue("@classId", attendance.ClassId);
                        checkCmd.Parameters.AddWithValue("@attendanceDate", attendance.AttendanceDate.Date);

                        var result = checkCmd.ExecuteScalar();
                        if (result != null)
                            existingId = Convert.ToInt32(result);
                    }

                    string query;
                    if (existingId > 0)
                    {
                        // Update existing record
                        query = @"UPDATE attendance SET 
                                status = @status,
                                remarks = @remarks
                                WHERE id = @id";
                    }
                    else
                    {
                        // Insert new record
                        query = @"INSERT INTO attendance (enrollment_id, student_id, class_id, attendance_date, status, remarks) 
                                VALUES (@enrollmentId, @studentId, @classId, @attendanceDate, @status, @remarks)";
                    }

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        if (existingId > 0)
                        {
                            cmd.Parameters.AddWithValue("@id", existingId);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@enrollmentId", attendance.EnrollmentId);
                            cmd.Parameters.AddWithValue("@studentId", attendance.StudentId);
                            cmd.Parameters.AddWithValue("@classId", attendance.ClassId);
                            cmd.Parameters.AddWithValue("@attendanceDate", attendance.AttendanceDate.Date);
                        }
                        cmd.Parameters.AddWithValue("@status", attendance.Status);
                        cmd.Parameters.AddWithValue("@remarks", attendance.Remarks ?? string.Empty);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Gets attendance records for a class on a specific date
        /// </summary>
        public List<Attendance> GetAttendanceByClassAndDate(int classId, DateTime date, out string errorMessage)
        {
            errorMessage = string.Empty;
            var attendanceList = new List<Attendance>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT a.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name
                                   FROM attendance a
                                   JOIN students s ON a.student_id = s.id
                                   JOIN classes c ON a.class_id = c.id
                                   WHERE a.class_id = @classId 
                                   AND DATE(a.attendance_date) = DATE(@date)
                                   ORDER BY s.last_name, s.first_name";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classId", classId);
                        cmd.Parameters.AddWithValue("@date", date.Date);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                attendanceList.Add(new Attendance
                                {
                                    Id = reader.GetInt32("id"),
                                    EnrollmentId = reader.GetInt32("enrollment_id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    AttendanceDate = reader.GetDateTime("attendance_date"),
                                    Status = reader.GetString("status"),
                                    Remarks = reader.IsDBNull(reader.GetOrdinal("remarks")) ? "" : reader.GetString("remarks"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return attendanceList;
        }

        /// <summary>
        /// Gets attendance history for a student in a class
        /// </summary>
        public List<Attendance> GetAttendanceByStudentAndClass(int studentId, int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var attendanceList = new List<Attendance>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT a.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name
                                   FROM attendance a
                                   JOIN students s ON a.student_id = s.id
                                   JOIN classes c ON a.class_id = c.id
                                   WHERE a.student_id = @studentId 
                                   AND a.class_id = @classId
                                   ORDER BY a.attendance_date DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@classId", classId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                attendanceList.Add(new Attendance
                                {
                                    Id = reader.GetInt32("id"),
                                    EnrollmentId = reader.GetInt32("enrollment_id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    AttendanceDate = reader.GetDateTime("attendance_date"),
                                    Status = reader.GetString("status"),
                                    Remarks = reader.IsDBNull(reader.GetOrdinal("remarks")) ? "" : reader.GetString("remarks"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return attendanceList;
        }

        /// <summary>
        /// Gets attendance summary for a class
        /// </summary>
        public List<AttendanceSummary> GetAttendanceSummaryByClass(int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var summaryList = new List<AttendanceSummary>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT 
                                   s.id as student_id,
                                   s.student_number,
                                   CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.id as class_id,
                                   c.class_code,
                                   c.class_name,
                                   COUNT(*) as total_sessions,
                                   SUM(CASE WHEN a.status = 'Present' THEN 1 ELSE 0 END) as present_count,
                                   SUM(CASE WHEN a.status = 'Absent' THEN 1 ELSE 0 END) as absent_count,
                                   SUM(CASE WHEN a.status = 'Late' THEN 1 ELSE 0 END) as late_count,
                                   ROUND((SUM(CASE WHEN a.status = 'Present' THEN 1 ELSE 0 END) / COUNT(*)) * 100, 2) as attendance_percentage
                                   FROM attendance a
                                   JOIN students s ON a.student_id = s.id
                                   JOIN classes c ON a.class_id = c.id
                                   WHERE a.class_id = @classId
                                   GROUP BY s.id, c.id
                                   ORDER BY s.last_name, s.first_name";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classId", classId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                summaryList.Add(new AttendanceSummary
                                {
                                    StudentId = reader.GetInt32("student_id"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassId = reader.GetInt32("class_id"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    TotalSessions = reader.GetInt32("total_sessions"),
                                    PresentCount = reader.GetInt32("present_count"),
                                    AbsentCount = reader.GetInt32("absent_count"),
                                    LateCount = reader.GetInt32("late_count"),
                                    AttendancePercentage = reader.GetDecimal("attendance_percentage")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return summaryList;
        }
    }
}