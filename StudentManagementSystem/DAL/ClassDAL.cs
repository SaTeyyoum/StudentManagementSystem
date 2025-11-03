using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for Class operations
    /// </summary>
    public class ClassDAL
    {
        /// <summary>
        /// Adds a new class
        /// </summary>
        public bool AddClass(Class classObj, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO classes (class_code, class_name, description, instructor_name, 
                                   schedule, room, max_students, semester, academic_year, is_active) 
                                   VALUES (@classCode, @className, @description, @instructorName, 
                                   @schedule, @room, @maxStudents, @semester, @academicYear, @isActive)";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classCode", classObj.ClassCode);
                        cmd.Parameters.AddWithValue("@className", classObj.ClassName);
                        cmd.Parameters.AddWithValue("@description", classObj.Description ?? string.Empty);
                        cmd.Parameters.AddWithValue("@instructorName", classObj.InstructorName);
                        cmd.Parameters.AddWithValue("@schedule", classObj.Schedule);
                        cmd.Parameters.AddWithValue("@room", classObj.Room ?? string.Empty);
                        cmd.Parameters.AddWithValue("@maxStudents", classObj.MaxStudents);
                        cmd.Parameters.AddWithValue("@semester", classObj.Semester);
                        cmd.Parameters.AddWithValue("@academicYear", classObj.AcademicYear);
                        cmd.Parameters.AddWithValue("@isActive", classObj.IsActive);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    errorMessage = "Class code already exists!";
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
        /// Updates an existing class
        /// </summary>
        public bool UpdateClass(Class classObj, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE classes SET 
                                   class_code = @classCode,
                                   class_name = @className,
                                   description = @description,
                                   instructor_name = @instructorName,
                                   schedule = @schedule,
                                   room = @room,
                                   max_students = @maxStudents,
                                   semester = @semester,
                                   academic_year = @academicYear,
                                   is_active = @isActive
                                   WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", classObj.Id);
                        cmd.Parameters.AddWithValue("@classCode", classObj.ClassCode);
                        cmd.Parameters.AddWithValue("@className", classObj.ClassName);
                        cmd.Parameters.AddWithValue("@description", classObj.Description ?? string.Empty);
                        cmd.Parameters.AddWithValue("@instructorName", classObj.InstructorName);
                        cmd.Parameters.AddWithValue("@schedule", classObj.Schedule);
                        cmd.Parameters.AddWithValue("@room", classObj.Room ?? string.Empty);
                        cmd.Parameters.AddWithValue("@maxStudents", classObj.MaxStudents);
                        cmd.Parameters.AddWithValue("@semester", classObj.Semester);
                        cmd.Parameters.AddWithValue("@academicYear", classObj.AcademicYear);
                        cmd.Parameters.AddWithValue("@isActive", classObj.IsActive);

                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                    errorMessage = "Class code already exists!";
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
        /// Deletes a class
        /// </summary>
        public bool DeleteClass(int classId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM classes WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", classId);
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
        /// Gets all classes with enrollment count
        /// </summary>
        public List<Class> GetAllClasses(out string errorMessage)
        {
            errorMessage = string.Empty;
            var classes = new List<Class>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT c.*, 
                                   COUNT(e.id) as enrolled_count
                                   FROM classes c
                                   LEFT JOIN enrollments e ON c.id = e.class_id AND e.status = 'Active'
                                   GROUP BY c.id
                                   ORDER BY c.class_code";

                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            classes.Add(new Class
                            {
                                Id = reader.GetInt32("id"),
                                ClassCode = reader.GetString("class_code"),
                                ClassName = reader.GetString("class_name"),
                                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                InstructorName = reader.GetString("instructor_name"),
                                Schedule = reader.GetString("schedule"),
                                Room = reader.IsDBNull(reader.GetOrdinal("room")) ? "" : reader.GetString("room"),
                                MaxStudents = reader.GetInt32("max_students"),
                                Semester = reader.GetString("semester"),
                                AcademicYear = reader.GetString("academic_year"),
                                IsActive = reader.GetBoolean("is_active"),
                                EnrolledCount = reader.GetInt32("enrolled_count")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return classes;
        }

        /// <summary>
        /// Gets active classes only
        /// </summary>
        public List<Class> GetActiveClasses(out string errorMessage)
        {
            errorMessage = string.Empty;
            var classes = new List<Class>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT c.*, 
                                   COUNT(e.id) as enrolled_count
                                   FROM classes c
                                   LEFT JOIN enrollments e ON c.id = e.class_id AND e.status = 'Active'
                                   WHERE c.is_active = TRUE
                                   GROUP BY c.id
                                   ORDER BY c.class_code";

                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            classes.Add(new Class
                            {
                                Id = reader.GetInt32("id"),
                                ClassCode = reader.GetString("class_code"),
                                ClassName = reader.GetString("class_name"),
                                Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                InstructorName = reader.GetString("instructor_name"),
                                Schedule = reader.GetString("schedule"),
                                Room = reader.IsDBNull(reader.GetOrdinal("room")) ? "" : reader.GetString("room"),
                                MaxStudents = reader.GetInt32("max_students"),
                                Semester = reader.GetString("semester"),
                                AcademicYear = reader.GetString("academic_year"),
                                IsActive = reader.GetBoolean("is_active"),
                                EnrolledCount = reader.GetInt32("enrolled_count")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return classes;
        }

        /// <summary>
        /// Gets a class by ID
        /// </summary>
        public Class GetClassById(int id, out string errorMessage)
        {
            errorMessage = string.Empty;
            Class classObj = null;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM classes WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                classObj = new Class
                                {
                                    Id = reader.GetInt32("id"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                    InstructorName = reader.GetString("instructor_name"),
                                    Schedule = reader.GetString("schedule"),
                                    Room = reader.IsDBNull(reader.GetOrdinal("room")) ? "" : reader.GetString("room"),
                                    MaxStudents = reader.GetInt32("max_students"),
                                    Semester = reader.GetString("semester"),
                                    AcademicYear = reader.GetString("academic_year"),
                                    IsActive = reader.GetBoolean("is_active")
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

            return classObj;
        }

        /// <summary>
        /// Searches classes by code or name
        /// </summary>
        public List<Class> SearchClasses(string searchTerm, out string errorMessage)
        {
            errorMessage = string.Empty;
            var classes = new List<Class>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT c.*, 
                                   COUNT(e.id) as enrolled_count
                                   FROM classes c
                                   LEFT JOIN enrollments e ON c.id = e.class_id AND e.status = 'Active'
                                   WHERE c.class_code LIKE @search 
                                   OR c.class_name LIKE @search 
                                   OR c.instructor_name LIKE @search
                                   GROUP BY c.id
                                   ORDER BY c.class_code";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                classes.Add(new Class
                                {
                                    Id = reader.GetInt32("id"),
                                    ClassCode = reader.GetString("class_code"),
                                    ClassName = reader.GetString("class_name"),
                                    Description = reader.IsDBNull(reader.GetOrdinal("description")) ? "" : reader.GetString("description"),
                                    InstructorName = reader.GetString("instructor_name"),
                                    Schedule = reader.GetString("schedule"),
                                    Room = reader.IsDBNull(reader.GetOrdinal("room")) ? "" : reader.GetString("room"),
                                    MaxStudents = reader.GetInt32("max_students"),
                                    Semester = reader.GetString("semester"),
                                    AcademicYear = reader.GetString("academic_year"),
                                    IsActive = reader.GetBoolean("is_active"),
                                    EnrolledCount = reader.GetInt32("enrolled_count")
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

            return classes;
        }

        /// <summary>
        /// Checks if class code exists
        /// </summary>
        public bool ClassCodeExists(string classCode, int excludeId = 0)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM classes WHERE class_code = @classCode AND id != @excludeId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@classCode", classCode);
                        cmd.Parameters.AddWithValue("@excludeId", excludeId);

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
    }
}