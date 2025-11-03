using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using static StudentManagementSystem.Models.Grade;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for Grade operations
    /// </summary>
    public class GradeBLL
    {
        /// <summary>
        /// Adds a new grade record
        /// </summary>
        public bool AddGrade(Grade grade, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO grades (enrollment_id, student_id, class_id, grade_type, 
                                   grade_name, score, max_score, weight, grade_date, remarks) 
                                   VALUES (@enrollmentId, @studentId, @classId, @gradeType, 
                                   @gradeName, @score, @maxScore, @weight, @gradeDate, @remarks)";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@enrollmentId", grade.EnrollmentId);
                        cmd.Parameters.AddWithValue("@studentId", grade.StudentId);
                        cmd.Parameters.AddWithValue("@classId", grade.ClassId);
                        cmd.Parameters.AddWithValue("@gradeType", grade.GradeType);
                        cmd.Parameters.AddWithValue("@gradeName", grade.GradeName);
                        cmd.Parameters.AddWithValue("@score", grade.Score);
                        cmd.Parameters.AddWithValue("@maxScore", grade.MaxScore);
                        cmd.Parameters.AddWithValue("@weight", grade.Weight);
                        cmd.Parameters.AddWithValue("@gradeDate", grade.GradeDate.Date);
                        cmd.Parameters.AddWithValue("@remarks", grade.Remarks ?? string.Empty);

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
        /// Updates an existing grade record
        /// </summary>
        public bool UpdateGrade(Grade grade, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE grades SET 
                                   grade_type = @gradeType,
                                   grade_name = @gradeName,
                                   score = @score,
                                   max_score = @maxScore,
                                   weight = @weight,
                                   grade_date = @gradeDate,
                                   remarks = @remarks
                                   WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", grade.Id);
                        cmd.Parameters.AddWithValue("@gradeType", grade.GradeType);
                        cmd.Parameters.AddWithValue("@gradeName", grade.GradeName);
                        cmd.Parameters.AddWithValue("@score", grade.Score);
                        cmd.Parameters.AddWithValue("@maxScore", grade.MaxScore);
                        cmd.Parameters.AddWithValue("@weight", grade.Weight);
                        cmd.Parameters.AddWithValue("@gradeDate", grade.GradeDate.Date);
                        cmd.Parameters.AddWithValue("@remarks", grade.Remarks ?? string.Empty);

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
        /// Deletes a grade record
        /// </summary>
        public bool DeleteGrade(int gradeId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM grades WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", gradeId);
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
        /// Gets all grades for a specific class
        /// </summary>
        public List<Grade> GetGradesByClass(int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var grades = new List<Grade>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT g.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name
                                   FROM grades g
                                   JOIN students s ON g.student_id = s.id
                                   JOIN classes c ON g.class_id = c.id
                                   WHERE g.class_id = @classId
                                   ORDER BY s.last_name, s.first_name, g.grade_date DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classId", classId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                grades.Add(new Grade
                                {
                                    Id = reader.GetInt32("id"),
                                    EnrollmentId = reader.GetInt32("enrollment_id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    GradeType = reader.GetString("grade_type"),
                                    GradeName = reader.GetString("grade_name"),
                                    Score = reader.GetDecimal("score"),
                                    MaxScore = reader.GetDecimal("max_score"),
                                    Weight = reader.GetDecimal("weight"),
                                    GradeDate = reader.GetDateTime("grade_date"),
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

            return grades;
        }

        /// <summary>
        /// Gets all grades for a specific student in a class
        /// </summary>
        public List<Grade> GetGradesByStudentAndClass(int studentId, int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var grades = new List<Grade>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT g.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name
                                   FROM grades g
                                   JOIN students s ON g.student_id = s.id
                                   JOIN classes c ON g.class_id = c.id
                                   WHERE g.student_id = @studentId 
                                   AND g.class_id = @classId
                                   ORDER BY g.grade_date DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@classId", classId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                grades.Add(new Grade
                                {
                                    Id = reader.GetInt32("id"),
                                    EnrollmentId = reader.GetInt32("enrollment_id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    GradeType = reader.GetString("grade_type"),
                                    GradeName = reader.GetString("grade_name"),
                                    Score = reader.GetDecimal("score"),
                                    MaxScore = reader.GetDecimal("max_score"),
                                    Weight = reader.GetDecimal("weight"),
                                    GradeDate = reader.GetDateTime("grade_date"),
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

            return grades;
        }

        /// <summary>
        /// Gets grade summary for all students in a class
        /// </summary>
        public List<GradeSummary> GetGradeSummaryByClass(int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var summaryList = new List<GradeSummary>();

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
                                   COUNT(g.id) as total_grades,
                                   SUM(g.weight) as total_weight,
                                   SUM((g.score / g.max_score) * g.weight) as total_weighted_score,
                                   AVG((g.score / g.max_score) * 100) as average_score
                                   FROM grades g
                                   JOIN students s ON g.student_id = s.id
                                   JOIN classes c ON g.class_id = c.id
                                   WHERE g.class_id = @classId
                                   GROUP BY s.id, c.id
                                   ORDER BY s.last_name, s.first_name";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classId", classId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                summaryList.Add(new GradeSummary
                                {
                                    StudentId = reader.GetInt32("student_id"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassId = reader.GetInt32("class_id"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    TotalGrades = reader.GetInt32("total_grades"),
                                    TotalWeight = reader.GetDecimal("total_weight"),
                                    TotalWeightedScore = reader.GetDecimal("total_weighted_score"),
                                    AverageScore = reader.GetDecimal("average_score")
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

        /// <summary>
        /// Gets grade summary for a specific student
        /// </summary>
        public GradeSummary GetGradeSummaryByStudent(int studentId, int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            GradeSummary summary = null;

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
                                   COUNT(g.id) as total_grades,
                                   SUM(g.weight) as total_weight,
                                   SUM((g.score / g.max_score) * g.weight) as total_weighted_score,
                                   AVG((g.score / g.max_score) * 100) as average_score
                                   FROM grades g
                                   JOIN students s ON g.student_id = s.id
                                   JOIN classes c ON g.class_id = c.id
                                   WHERE g.student_id = @studentId 
                                   AND g.class_id = @classId
                                   GROUP BY s.id, c.id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@classId", classId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                summary = new GradeSummary
                                {
                                    StudentId = reader.GetInt32("student_id"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassId = reader.GetInt32("class_id"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    TotalGrades = reader.GetInt32("total_grades"),
                                    TotalWeight = reader.GetDecimal("total_weight"),
                                    TotalWeightedScore = reader.GetDecimal("total_weighted_score"),
                                    AverageScore = reader.GetDecimal("average_score")
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return summary;
        }

        /// <summary>
        /// Updates final grade in enrollment table based on calculated grades
        /// </summary>
        public bool UpdateFinalGrade(int enrollmentId, decimal finalGrade, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "UPDATE enrollments SET final_grade = @finalGrade WHERE id = @enrollmentId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);
                        cmd.Parameters.AddWithValue("@finalGrade", finalGrade);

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

        internal bool SaveGradesBatch(List<Enrollment> updates, out string msg)
        {
            throw new NotImplementedException();
        }

        internal void UpdateFinalGrade(object id, decimal finalGrade, out string? _)
        {
            throw new NotImplementedException();
        }
    }
}