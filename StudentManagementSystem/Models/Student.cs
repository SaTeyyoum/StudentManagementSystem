using System;

namespace StudentManagementSystem.Models
{
    /// <summary>
    /// Represents a student entity with all necessary properties
    /// </summary>
    public class Student
    {
        public int Id { get; set; }
        public string StudentNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Course { get; set; }
        public int YearLevel { get; set; }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Student()
        {
            StudentNumber = string.Empty;
            FirstName = string.Empty;
            LastName = string.Empty;
            Gender = "Male";
            DateOfBirth = DateTime.Now;
            Course = string.Empty;
            YearLevel = 1;
        }

        /// <summary>
        /// Parameterized constructor for creating student objects
        /// </summary>
        public Student(int id, string studentNumber, string firstName, string lastName,
                      string gender, DateTime dateOfBirth, string course, int yearLevel)
        {
            Id = id;
            StudentNumber = studentNumber;
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            DateOfBirth = dateOfBirth;
            Course = course;
            YearLevel = yearLevel;
        }

        /// <summary>
        /// Gets the full name of the student
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Gets the age based on date of birth
        /// </summary>
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - DateOfBirth.Year;
                if (DateOfBirth.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

        /// <summary>
        /// Override ToString for display purposes
        /// </summary>
        public override string ToString()
        {
            return $"{StudentNumber} - {FullName}";
        }
    }
}