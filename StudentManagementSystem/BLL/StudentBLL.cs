using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StudentManagementSystem.BLL
{
    /// <summary>
    /// Business Logic Layer for Student operations
    /// Validates data and coordinates between presentation and data layers
    /// </summary>
    public class StudentBLL
    {
        private readonly StudentDAL _studentDAL;

        public StudentBLL()
        {
            _studentDAL = new StudentDAL();
        }

        /// <summary>
        /// Validates student data before processing
        /// </summary>
        private bool ValidateStudent(Student student, out string validationMessage)
        {
            validationMessage = string.Empty;

            // Check for empty or null student number
            if (string.IsNullOrWhiteSpace(student.StudentNumber))
            {
                validationMessage = "Student number is required.";
                return false;
            }

            // Check for empty or null first name
            if (string.IsNullOrWhiteSpace(student.FirstName))
            {
                validationMessage = "First name is required.";
                return false;
            }

            // Check for empty or null last name
            if (string.IsNullOrWhiteSpace(student.LastName))
            {
                validationMessage = "Last name is required.";
                return false;
            }

            // Validate gender
            if (student.Gender != "Male" && student.Gender != "Female")
            {
                validationMessage = "Please select a valid gender.";
                return false;
            }

            // Validate date of birth (must be in the past and reasonable)
            if (student.DateOfBirth >= DateTime.Today)
            {
                validationMessage = "Date of birth must be in the past.";
                return false;
            }

            if (student.DateOfBirth.Year < 1900)
            {
                validationMessage = "Please enter a valid date of birth.";
                return false;
            }

            // Calculate age
            int age = DateTime.Today.Year - student.DateOfBirth.Year;
            if (student.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < 15 || age > 100)
            {
                validationMessage = "Student age must be between 15 and 100 years.";
                return false;
            }

            // Check for empty or null course
            if (string.IsNullOrWhiteSpace(student.Course))
            {
                validationMessage = "Course is required.";
                return false;
            }

            // Validate year level
            if (student.YearLevel < 1 || student.YearLevel > 6)
            {
                validationMessage = "Year level must be between 1 and 6.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Adds a new student with validation
        /// </summary>
        public bool AddStudent(Student student, out string message)
        {
            message = string.Empty;

            // Validate student data
            if (!ValidateStudent(student, out string validationMessage))
            {
                message = validationMessage;
                return false;
            }

            // Trim whitespace from text fields
            student.StudentNumber = student.StudentNumber.Trim();
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Course = student.Course.Trim();

            // Check if student number already exists
            if (_studentDAL.StudentNumberExists(student.StudentNumber))
            {
                message = "Student number already exists!";
                return false;
            }

            // Add student to database
            bool result = _studentDAL.AddStudent(student, out string errorMessage);

            if (result)
            {
                message = "Student added successfully!";
            }
            else
            {
                message = errorMessage;
            }

            return result;
        }

        /// <summary>
        /// Updates an existing student with validation
        /// </summary>
        public bool UpdateStudent(Student student, out string message)
        {
            message = string.Empty;

            // Validate student ID
            if (student.Id <= 0)
            {
                message = "Invalid student ID.";
                return false;
            }

            // Validate student data
            if (!ValidateStudent(student, out string validationMessage))
            {
                message = validationMessage;
                return false;
            }

            // Trim whitespace from text fields
            student.StudentNumber = student.StudentNumber.Trim();
            student.FirstName = student.FirstName.Trim();
            student.LastName = student.LastName.Trim();
            student.Course = student.Course.Trim();

            // Check if student number already exists (excluding current student)
            if (_studentDAL.StudentNumberExists(student.StudentNumber, student.Id))
            {
                message = "Student number already exists!";
                return false;
            }

            // Update student in database
            bool result = _studentDAL.UpdateStudent(student, out string errorMessage);

            if (result)
            {
                message = "Student updated successfully!";
            }
            else
            {
                message = errorMessage;
            }

            return result;
        }

        /// <summary>
        /// Deletes a student by ID
        /// </summary>
        public bool DeleteStudent(int studentId, out string message)
        {
            message = string.Empty;

            if (studentId <= 0)
            {
                message = "Invalid student ID.";
                return false;
            }

            bool result = _studentDAL.DeleteStudent(studentId, out string errorMessage);

            if (result)
            {
                message = "Student deleted successfully!";
            }
            else
            {
                message = errorMessage;
            }

            return result;
        }

        /// <summary>
        /// Retrieves all students
        /// </summary>
        public List<Student> GetAllStudents(out string message)
        {
            return _studentDAL.GetAllStudents(out message);
        }

        /// <summary>
        /// Searches for students by name or student number
        /// </summary>
        public List<Student> SearchStudents(string searchTerm, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                message = "Please enter a search term.";
                return new List<Student>();
            }

            return _studentDAL.SearchStudents(searchTerm.Trim(), out message);
        }

        /// <summary>
        /// Gets a student by ID
        /// </summary>
        public Student GetStudentById(int id, out string message)
        {
            if (id <= 0)
            {
                message = "Invalid student ID.";
                return null;
            }

            return _studentDAL.GetStudentById(id, out message);
        }

        /// <summary>
        /// Gets available courses (can be expanded to read from database)
        /// </summary>
        public List<string> GetAvailableCourses()
        {
            return new List<string>
            {
                "Computer Science",
                "Information Technology",
                "Computer Engineering",
                "Software Engineering",
                "Data Science",
                "Cybersecurity",
                "Information Systems",
                "Web Development",
                "Mobile Development",
                "Game Development"
            };
        }
        public bool ExportToCSV(string filePath, out string message)
        {
            var students = GetAllStudents(out message);
            if (students.Count == 0) return false;

            try
            {
                using (var writer = new StreamWriter(filePath))
                {
                    writer.WriteLine("ID,StudentNumber,FirstName,LastName,Gender,DateOfBirth,Course,YearLevel");
                    foreach (var s in students)
                    {
                        writer.WriteLine($"{s.Id},{s.StudentNumber},{s.FirstName},{s.LastName}," +
                                       $"{s.Gender},{s.DateOfBirth:yyyy-MM-dd},{s.Course},{s.YearLevel}");
                    }
                }
                message = "Export successful!";
                return true;
            }
            catch (Exception ex)
            {
                message = $"Export failed: {ex.Message}";
                return false;
            }
        }
        /// <summary>
        /// Tests database connection
        /// </summary>
        public bool TestConnection(out string message)
        {
            return DatabaseConnection.TestConnection(out message);
        }
    }
}