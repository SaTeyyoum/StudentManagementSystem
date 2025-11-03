using MySql.Data.MySqlClient;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace StudentManagementSystem.DAL
{
    /// <summary>
    /// Data Access Layer for Student operations
    /// Handles all database interactions for student records
    /// </summary>
    public class StudentDAL
    {
        /// <summary>
        /// Adds a new student to the database
        /// </summary>
        public bool AddStudent(Student student, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"INSERT INTO students (student_number, first_name, last_name, gender, 
                                   date_of_birth, course, year_level) 
                                   VALUES (@studentNumber, @firstName, @lastName, @gender, 
                                   @dateOfBirth, @course, @yearLevel)";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        // Use parameterized queries to prevent SQL injection
                        cmd.Parameters.AddWithValue("@studentNumber", student.StudentNumber);
                        cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", student.LastName);
                        cmd.Parameters.AddWithValue("@gender", student.Gender);
                        cmd.Parameters.AddWithValue("@dateOfBirth", student.DateOfBirth.Date);
                        cmd.Parameters.AddWithValue("@course", student.Course);
                        cmd.Parameters.AddWithValue("@yearLevel", student.YearLevel);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) // Duplicate entry error
                {
                    errorMessage = "Student number already exists!";
                }
                else
                {
                    errorMessage = $"Database error: {ex.Message}";
                }
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Updates an existing student record
        /// </summary>
        public bool UpdateStudent(Student student, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"UPDATE students SET 
                                   student_number = @studentNumber,
                                   first_name = @firstName,
                                   last_name = @lastName,
                                   gender = @gender,
                                   date_of_birth = @dateOfBirth,
                                   course = @course,
                                   year_level = @yearLevel
                                   WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", student.Id);
                        cmd.Parameters.AddWithValue("@studentNumber", student.StudentNumber);
                        cmd.Parameters.AddWithValue("@firstName", student.FirstName);
                        cmd.Parameters.AddWithValue("@lastName", student.LastName);
                        cmd.Parameters.AddWithValue("@gender", student.Gender);
                        cmd.Parameters.AddWithValue("@dateOfBirth", student.DateOfBirth.Date);
                        cmd.Parameters.AddWithValue("@course", student.Course);
                        cmd.Parameters.AddWithValue("@yearLevel", student.YearLevel);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062)
                {
                    errorMessage = "Student number already exists!";
                }
                else
                {
                    errorMessage = $"Database error: {ex.Message}";
                }
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// Deletes a student record by ID
        /// </summary>
        public bool DeleteStudent(int studentId, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "DELETE FROM students WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", studentId);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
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
        /// Retrieves all students from the database
        /// </summary>
        public List<Student> GetAllStudents(out string errorMessage)
        {
            errorMessage = string.Empty;
            var students = new List<Student>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM students ORDER BY id";

                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            students.Add(new Student
                            {
                                Id = reader.GetInt32("id"),
                                StudentNumber = reader.GetString("student_number"),
                                FirstName = reader.GetString("first_name"),
                                LastName = reader.GetString("last_name"),
                                Gender = reader.GetString("gender"),
                                DateOfBirth = reader.GetDateTime("date_of_birth"),
                                Course = reader.GetString("course"),
                                YearLevel = reader.GetInt32("year_level")
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Error: {ex.Message}";
            }

            return students;
        }

        /// <summary>
        /// Searches for students by name or student number
        /// </summary>
        public List<Student> SearchStudents(string searchTerm, out string errorMessage)
        {
            errorMessage = string.Empty;
            var students = new List<Student>();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = @"SELECT * FROM students 
                                   WHERE student_number LIKE @search 
                                   OR first_name LIKE @search 
                                   OR last_name LIKE @search 
                                   ORDER BY id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@search", $"%{searchTerm}%");

                        using (var reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                students.Add(new Student
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentNumber = reader.GetString("student_number"),
                                    FirstName = reader.GetString("first_name"),
                                    LastName = reader.GetString("last_name"),
                                    Gender = reader.GetString("gender"),
                                    DateOfBirth = reader.GetDateTime("date_of_birth"),
                                    Course = reader.GetString("course"),
                                    YearLevel = reader.GetInt32("year_level")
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

            return students;
        }

        /// <summary>
        /// Gets a student by ID
        /// </summary>
        public Student GetStudentById(int id, out string errorMessage)
        {
            errorMessage = string.Empty;
            Student student = null;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT * FROM students WHERE id = @id";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", id);

                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                student = new Student
                                {
                                    Id = reader.GetInt32("id"),
                                    StudentNumber = reader.GetString("student_number"),
                                    FirstName = reader.GetString("first_name"),
                                    LastName = reader.GetString("last_name"),
                                    Gender = reader.GetString("gender"),
                                    DateOfBirth = reader.GetDateTime("date_of_birth"),
                                    Course = reader.GetString("course"),
                                    YearLevel = reader.GetInt32("year_level")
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

            return student;
        }

        /// <summary>
        /// Checks if a student number already exists
        /// </summary>
        public bool StudentNumberExists(string studentNumber, int excludeId = 0)
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    string query = "SELECT COUNT(*) FROM students WHERE student_number = @studentNumber AND id != @excludeId";

                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@studentNumber", studentNumber);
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