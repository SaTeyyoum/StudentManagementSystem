using StudentManagementSystem.BLL;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    /// <summary>
    /// Main form for Student Management System
    /// Provides UI for CRUD operations on student records
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly StudentBLL _studentBLL;
        private int _selectedStudentId = 0;

        public MainForm()
        {
            InitializeComponent();

            _studentBLL = new StudentBLL();
        }

        /// <summary>
        /// Form load event - Initialize form components and load data
        /// </summary>
        private void MainForm_Load(object sender, EventArgs e)
        {
            // Display logged in user info
            if (Program.CurrentUser != null)
            {
                this.Text = $"Student Management System - Welcome, {Program.CurrentUser.FullName} ({Program.CurrentUser.Role})";
            }

            // Test database connection
            if (!_studentBLL.TestConnection(out string errorMessage))
            {
                MessageBox.Show($"Database connection failed!\n\n{errorMessage}\n\nPlease check your connection settings in DatabaseConnection.cs",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Load courses into combo box
            LoadCourses();

            // Set default values
            cmbGender.SelectedIndex = 0;
            dtpDateOfBirth.Value = DateTime.Now.AddYears(-18);

            // Load all students
            LoadStudents();

            // Configure DataGridView
            ConfigureDataGridView();
        }

        /// <summary>
        /// Loads available courses into combo box
        /// </summary>
        private void LoadCourses()
        {
            var courses = _studentBLL.GetAvailableCourses();
            cmbCourse.DataSource = courses;
            cmbCourse.SelectedIndex = 0;
        }

        /// <summary>
        /// Configures DataGridView appearance and columns
        /// </summary>
        private void ConfigureDataGridView()
        {
            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.MultiSelect = false;

            // Set column headers styling
            dgvStudents.EnableHeadersVisualStyles = false;
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvStudents.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvStudents.ColumnHeadersHeight = 40;

            // Alternating row colors
            dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
        }

        /// <summary>
        /// Loads all students into the DataGridView
        /// </summary>
        private void LoadStudents()
        {
            var students = _studentBLL.GetAllStudents(out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvStudents.DataSource = students;

            // Format columns if data exists
            if (dgvStudents.Columns.Count > 0)
            {
                dgvStudents.Columns["Id"].HeaderText = "ID";
                dgvStudents.Columns["Id"].Width = 50;
                dgvStudents.Columns["StudentNumber"].HeaderText = "Student Number";
                dgvStudents.Columns["FirstName"].HeaderText = "First Name";
                dgvStudents.Columns["LastName"].HeaderText = "Last Name";
                dgvStudents.Columns["Gender"].HeaderText = "Gender";
                dgvStudents.Columns["Gender"].Width = 80;
                dgvStudents.Columns["DateOfBirth"].HeaderText = "Date of Birth";
                dgvStudents.Columns["DateOfBirth"].DefaultCellStyle.Format = "MM/dd/yyyy";
                dgvStudents.Columns["Course"].HeaderText = "Course";
                dgvStudents.Columns["YearLevel"].HeaderText = "Year Level";
                dgvStudents.Columns["YearLevel"].Width = 80;

                // Hide computed properties
                if (dgvStudents.Columns.Contains("FullName"))
                    dgvStudents.Columns["FullName"].Visible = false;
                if (dgvStudents.Columns.Contains("Age"))
                    dgvStudents.Columns["Age"].Visible = false;
            }
        }

        /// <summary>
        /// Add button click event - Adds new student
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Create student object from form data
            var student = new Student
            {
                StudentNumber = txtStudentNumber.Text,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                DateOfBirth = dtpDateOfBirth.Value,
                Course = cmbCourse.SelectedItem?.ToString() ?? "",
                YearLevel = (int)numYearLevel.Value
            };

            // Add student through BLL
            bool result = _studentBLL.AddStudent(student, out string message);

            if (result)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Update button click event - Updates existing student
        /// </summary>
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm update
            var confirmResult = MessageBox.Show("Are you sure you want to update this student?",
                "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
                return;

            // Create student object with updated data
            var student = new Student
            {
                Id = _selectedStudentId,
                StudentNumber = txtStudentNumber.Text,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                Gender = cmbGender.SelectedItem?.ToString() ?? "Male",
                DateOfBirth = dtpDateOfBirth.Value,
                Course = cmbCourse.SelectedItem?.ToString() ?? "",
                YearLevel = (int)numYearLevel.Value
            };

            // Update student through BLL
            bool result = _studentBLL.UpdateStudent(student, out string message);

            if (result)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Delete button click event - Deletes selected student
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedStudentId == 0)
            {
                MessageBox.Show("Please select a student to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Confirm deletion
            var confirmResult = MessageBox.Show(
                $"Are you sure you want to delete student {txtStudentNumber.Text}?\n\nThis action cannot be undone.",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult != DialogResult.Yes)
                return;

            // Delete student through BLL
            bool result = _studentBLL.DeleteStudent(_selectedStudentId, out string message);

            if (result)
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadStudents();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clear button click event - Clears all form fields
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Search button click event - Searches for students
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                MessageBox.Show("Please enter a search term.", "Empty Search",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var students = _studentBLL.SearchStudents(searchTerm, out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (students.Count == 0)
            {
                MessageBox.Show($"No students found matching '{searchTerm}'.", "No Results",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            dgvStudents.DataSource = students;
        }

        /// <summary>
        /// Refresh button click event - Reloads all students
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadStudents();
            ClearForm();
        }

        /// <summary>
        /// DataGridView cell click event - Loads selected student data into form
        /// </summary>
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvStudents.Rows[e.RowIndex];

                _selectedStudentId = Convert.ToInt32(row.Cells["Id"].Value);
                txtStudentNumber.Text = row.Cells["StudentNumber"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                cmbGender.SelectedItem = row.Cells["Gender"].Value.ToString();
                dtpDateOfBirth.Value = Convert.ToDateTime(row.Cells["DateOfBirth"].Value);
                cmbCourse.SelectedItem = row.Cells["Course"].Value.ToString();
                numYearLevel.Value = Convert.ToInt32(row.Cells["YearLevel"].Value);

                // Change button states
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading student data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Clears all form fields and resets state
        /// </summary>
        private void ClearForm()
        {
            _selectedStudentId = 0;
            txtStudentNumber.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            cmbGender.SelectedIndex = 0;
            dtpDateOfBirth.Value = DateTime.Now.AddYears(-18);
            cmbCourse.SelectedIndex = 0;
            numYearLevel.Value = 1;

            // Reset button states
            btnAdd.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            // Clear grid selection
            dgvStudents.ClearSelection();
        }

        private void btnManageClasses_Click(object sender, EventArgs e)
        {
            try
            {
                var classForm = new ClassManagementForm();
                classForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageAttendance_Click(object sender, EventArgs e)
        {
            try
            {
                var attendanceForm = new AttendanceForm();
                attendanceForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Attendance Tracking: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        

        private void btnManageEnrollment_Click(object sender, EventArgs e)
        {
            try
            {
                var enrollmentForm = new EnrollmentForm();
                enrollmentForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Enrollment Management: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnManageGrades_Click(object sender, EventArgs e)
        {
            try
            {
                var gradesForm = new GradesForm();
                gradesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Grades Management: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}