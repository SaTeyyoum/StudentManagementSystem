using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for Enrollment operations
    /// </summary>
    public class EnrollmentDAL
    {
        /// <summary>
        /// Enrolls a student in a class
        /// </summary>
        public bool EnrollStudent(Enrollment enrollment, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO enrollments (student_id, class_id, enrollment_date, status, remarks) 
                                   VALUES (@studentId, @classId, @enrollmentDate, @status, @remarks)";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", enrollment.StudentId);
                        cmd.Parameters.AddWithValue("@classId", enrollment.ClassId);
                        cmd.Parameters.AddWithValue("@enrollmentDate", enrollment.EnrollmentDate);
                        cmd.Parameters.AddWithValue("@status", enrollment.Status);
                        cmd.Parameters.AddWithValue("@remarks", enrollment.Remarks ?? string.Empty);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    errorMessage = "Student is already enrolled in this class!";
                else
                    errorMessage = $"Database error: {ex.Message}";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Updates an enrollment record
        /// </summary>
        public bool UpdateEnrollment(Enrollment enrollment, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE enrollments SET 
                                   status = @status,
                                   final_grade = @finalGrade,
                                   remarks = @remarks
                                   WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", enrollment.Id);
                        cmd.Parameters.AddWithValue("@status", enrollment.Status);
                        cmd.Parameters.AddWithValue("@finalGrade", enrollment.FinalGrade.HasValue ? (object)enrollment.FinalGrade.Value : DBNull.Value);
                        cmd.Parameters.AddWithValue("@remarks", enrollment.Remarks ?? string.Empty);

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
        /// Deletes an enrollment (drops a student from a class)
        /// </summary>
        public bool DeleteEnrollment(int enrollmentId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM enrollments WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", enrollmentId);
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
        /// Gets all enrollments with student and class details
        /// </summary>
        public List<Enrollment> GetAllEnrollments(out string errorMessage)
        {
            errorMessage = string.Empty;
            var enrollments = new List<Enrollment>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT e.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name, c.instructor_name
                                   FROM enrollments e
                                   JOIN students s ON e.student_id = s.id
                                   JOIN classes c ON e.class_id = c.id
                                   ORDER BY e.enrollment_date DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            enrollments.Add(new Enrollment
                            {
                                Id = reader.GetInt32("id"),
                                StudentId = reader.GetInt32("student_id"),
                                ClassId = reader.GetInt32("class_id"),
                                EnrollmentDate = reader.GetDateTime("enrollment_date"),
                                Status = reader.GetString("status"),
                                FinalGrade = reader.IsDBNull(reader.GetOrdinal("final_grade")) ? null : reader.GetDecimal("final_grade"),
                                Remarks = reader.IsDBNull(reader.GetOrdinal("remarks")) ? "" : reader.GetString("remarks"),
                                StudentNumber = reader.GetString("student_number"),
                                StudentName = reader.GetString("student_name"),
                                ClassCode = reader.GetString("class_code"),
                                ClassName = reader.GetString("class_name"),
                                InstructorName = reader.GetString("instructor_name")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return enrollments;
        }

        /// <summary>
        /// Gets enrollments for a specific student
        /// </summary>
        public List<Enrollment> GetEnrollmentsByStudent(int studentId, out string errorMessage)
        {
            errorMessage = string.Empty;
            var enrollments = new List<Enrollment>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT e.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name, c.instructor_name
                                   FROM enrollments e
                                   JOIN students s ON e.student_id = s.id
                                   JOIN classes c ON e.class_id = c.id
                                   WHERE e.student_id = @studentId
                                   ORDER BY e.enrollment_date DESC";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                enrollments.Add(new Enrollment
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    EnrollmentDate = reader.GetDateTime("enrollment_date"),
                                    Status = reader.GetString("status"),
                                    FinalGrade = reader.IsDBNull(reader.GetOrdinal("final_grade")) ? null : reader.GetDecimal("final_grade"),
                                    Remarks = reader.IsDBNull(reader.GetOrdinal("remarks")) ? "" : reader.GetString("remarks"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    InstructorName = reader.GetString("instructor_name")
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

            return enrollments;
        }

        /// <summary>
        /// Gets enrollments for a specific class
        /// </summary>
        public List<Enrollment> GetEnrollmentsByClass(int classId, string statusFilter, out string errorMessage)
        {
            errorMessage = string.Empty;
            var enrollments = new List<Enrollment>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"
                SELECT e.*, 
                       s.student_number, 
                       CONCAT(s.first_name, ' ', s.last_name) AS student_name,
                       c.class_code, c.class_name, c.instructor_name
                FROM enrollments e
                JOIN students s ON e.student_id = s.id
                JOIN classes c ON e.class_id = c.id
                WHERE e.class_id = @classId";

                    if (!string.IsNullOrEmpty(statusFilter))
                        query += " AND e.status = @status";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classId", classId);
                        if (!string.IsNullOrEmpty(statusFilter))
                            cmd.Parameters.AddWithValue("@status", statusFilter);

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                enrollments.Add(new Enrollment
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    EnrollmentDate = reader.GetDateTime("enrollment_date"),
                                    Status = reader.GetString("status"),
                                    FinalGrade = reader.IsDBNull("final_grade") ? null : (decimal?)reader.GetDecimal("final_grade"),
                                    Remarks = reader.IsDBNull("remarks") ? "" : reader.GetString("remarks"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    InstructorName = reader.GetString("instructor_name")
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
            }

            return enrollments;
        }

        /// <summary>
        /// Checks if a student is already enrolled in a class
        /// </summary>
        public bool IsStudentEnrolled(int studentId, int classId)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM enrollments WHERE student_id = @studentId AND class_id = @classId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentId", studentId);
                        cmd.Parameters.AddWithValue("@classId", classId);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Gets enrollment by ID
        /// </summary>
        public Enrollment GetEnrollmentById(int enrollmentId, out string errorMessage)
        {
            errorMessage = string.Empty;
            Enrollment enrollment = null;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT e.*, 
                                   s.student_number, CONCAT(s.first_name, ' ', s.last_name) as student_name,
                                   c.class_code, c.class_name, c.instructor_name
                                   FROM enrollments e
                                   JOIN students s ON e.student_id = s.id
                                   JOIN classes c ON e.class_id = c.id
                                   WHERE e.id = @enrollmentId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@enrollmentId", enrollmentId);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                enrollment = new Enrollment
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentId = reader.GetInt32("student_id"),
                                    ClassId = reader.GetInt32("class_id"),
                                    EnrollmentDate = reader.GetDateTime("enrollment_date"),
                                    Status = reader.GetString("status"),
                                    FinalGrade = reader.IsDBNull(reader.GetOrdinal("final_grade")) ? null : reader.GetDecimal("final_grade"),
                                    Remarks = reader.IsDBNull(reader.GetOrdinal("remarks")) ? "" : reader.GetString("remarks"),
                                    StudentNumber = reader.GetString("student_number"),
                                    StudentName = reader.GetString("student_name"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    InstructorName = reader.GetString("instructor_name")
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

            return enrollment;
        }
    }
}