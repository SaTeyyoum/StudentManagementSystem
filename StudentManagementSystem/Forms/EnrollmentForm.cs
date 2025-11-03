using System;
using System.Windows.Forms;
using StudentManagementSystem.BLL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem
{
    /// <summary>
    /// Enrollment management form - Enroll students in classes
    /// </summary>
    public partial class EnrollmentForm : Form
    {
        private readonly EnrollmentBLL _enrollmentBLL;
        private readonly StudentBLL _studentBLL;
        private readonly ClassBLL _classBLL;
        private int _selectedEnrollmentId = 0;

        public EnrollmentForm()
        {
            InitializeComponent();
            _enrollmentBLL = new EnrollmentBLL();
            _studentBLL = new StudentBLL();
            _classBLL = new ClassBLL();
        }

        private void EnrollmentForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
            LoadClasses();
            LoadFilterDropdowns();
            LoadEnrollments();
            ConfigureDataGridView();
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            cmbStatus.SelectedIndex = 0; // Active
            dtpEnrollmentDate.Value = DateTime.Today;
        }

        private void LoadStudents()
        {
            var students = _studentBLL.GetAllStudents(out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cmbStudent.DataSource = students;
            cmbStudent.DisplayMember = "FullName";
            cmbStudent.ValueMember = "Id";
            cmbStudent.SelectedIndex = -1;
        }

        private void LoadClasses()
        {
            var classes = _classBLL.GetActiveClasses(out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cmbClass.DataSource = classes;
            cmbClass.DisplayMember = "ClassName";
            cmbClass.ValueMember = "Id";
            cmbClass.SelectedIndex = -1;
        }

        private void LoadFilterDropdowns()
        {
            // Load students for filter
            var students = _studentBLL.GetAllStudents(out string errorMessage);
            if (students != null)
            {
                cmbFilterStudent.DataSource = students;
                cmbFilterStudent.DisplayMember = "FullName";
                cmbFilterStudent.ValueMember = "Id";
                cmbFilterStudent.SelectedIndex = -1;
            }

            // Load classes for filter
            var classes = _classBLL.GetActiveClasses(out errorMessage);
            if (classes != null)
            {
                cmbFilterClass.DataSource = classes;
                cmbFilterClass.DisplayMember = "ClassName";
                cmbFilterClass.ValueMember = "Id";
                cmbFilterClass.SelectedIndex = -1;
            }
        }

        private void ConfigureDataGridView()
        {
            dgvEnrollments.AutoGenerateColumns = true;
            dgvEnrollments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEnrollments.EnableHeadersVisualStyles = false;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            dgvEnrollments.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvEnrollments.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvEnrollments.ColumnHeadersHeight = 40;
            dgvEnrollments.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
        }

        private void LoadEnrollments()
        {
            var enrollments = _enrollmentBLL.GetAllEnrollments(out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvEnrollments.DataSource = enrollments;

            // Format columns
            if (dgvEnrollments.Columns.Count > 0)
            {
                dgvEnrollments.Columns["Id"].HeaderText = "ID";
                dgvEnrollments.Columns["Id"].Width = 50;
                dgvEnrollments.Columns["StudentId"].Visible = false;
                dgvEnrollments.Columns["ClassId"].Visible = false;
                dgvEnrollments.Columns["StudentNumber"].HeaderText = "Student #";
                dgvEnrollments.Columns["StudentName"].HeaderText = "Student Name";
                dgvEnrollments.Columns["ClassCode"].HeaderText = "Class Code";
                dgvEnrollments.Columns["ClassName"].HeaderText = "Class Name";
                dgvEnrollments.Columns["InstructorName"].HeaderText = "Instructor";
                dgvEnrollments.Columns["EnrollmentDate"].HeaderText = "Enrolled Date";
                dgvEnrollments.Columns["EnrollmentDate"].DefaultCellStyle.Format = "MM/dd/yyyy";
                dgvEnrollments.Columns["Status"].HeaderText = "Status";
                dgvEnrollments.Columns["Status"].Width = 80;
                dgvEnrollments.Columns["FinalGrade"].HeaderText = "Final Grade";
                dgvEnrollments.Columns["FinalGrade"].Width = 90;
                dgvEnrollments.Columns["Remarks"].HeaderText = "Remarks";
            }
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            if (cmbStudent.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a student.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStudent.Focus();
                return;
            }

            if (cmbClass.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a class.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbClass.Focus();
                return;
            }

            var enrollment = new Enrollment
            {
                StudentId = (int)cmbStudent.SelectedValue,
                ClassId = (int)cmbClass.SelectedValue,
                EnrollmentDate = dtpEnrollmentDate.Value,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Active",
                Remarks = txtRemarks.Text.Trim()
            };

            if (_enrollmentBLL.EnrollStudent(enrollment, out string message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEnrollments();
                ClearForm();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedEnrollmentId == 0)
            {
                MessageBox.Show("Please select an enrollment to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to update this enrollment?",
                "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
                return;

            var enrollment = new Enrollment
            {
                Id = _selectedEnrollmentId,
                Status = cmbStatus.SelectedItem?.ToString() ?? "Active",
                Remarks = txtRemarks.Text.Trim()
            };

            if (_enrollmentBLL.UpdateEnrollment(enrollment, out string message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEnrollments();
                ClearForm();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedEnrollmentId == 0)
            {
                MessageBox.Show("Please select an enrollment to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                "Are you sure you want to delete this enrollment?\n\n" +
                "This will also delete all attendance and grades associated with this enrollment!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult != DialogResult.Yes)
                return;

            if (_enrollmentBLL.DeleteEnrollment(_selectedEnrollmentId, out string message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadEnrollments();
                ClearForm();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnFilterByStudent_Click(object sender, EventArgs e)
        {
            if (cmbFilterStudent.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a student to filter.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int studentId = (int)cmbFilterStudent.SelectedValue;
            var enrollments = _enrollmentBLL.GetEnrollmentsByStudent(studentId, out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvEnrollments.DataSource = enrollments;

            if (enrollments.Count == 0)
            {
                MessageBox.Show("No enrollments found for this student.", "No Results",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnFilterByClass_Click(object sender, EventArgs e)
        {
            // 1. Validate class selection
            if (cmbClass.SelectedValue == null || !(cmbClass.SelectedValue is int classId))
            {
                MessageBox.Show("Please select a valid class.", "No Class Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Fetch ONLY ACTIVE enrollments for the selected class
            var enrollments = _enrollmentBLL.GetEnrollmentsByClass(classId, "Active", out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show($"Error loading enrollments:\n{errorMessage}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. Check if any active students are enrolled
            if (enrollments.Count == 0)
            {
                MessageBox.Show($"No active students are enrolled in:\n{cmbClass.Text}",
                    "No Active Enrollments", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvEnrollments.DataSource = null;
                return;
            }

            // 4. Bind to DataGridView
            dgvEnrollments.DataSource = enrollments;

            // 5. Optional: Format columns (adjust names to match your grid)
            if (dgvEnrollments.Columns.Count > 0)
            {
                dgvEnrollments.Columns["Id"].Visible = false;
                dgvEnrollments.Columns["StudentId"].Visible = false;
                dgvEnrollments.Columns["ClassId"].Visible = false;

                dgvEnrollments.Columns["StudentNumber"].HeaderText = "Student No.";
                dgvEnrollments.Columns["StudentName"].HeaderText = "Student Name";
                dgvEnrollments.Columns["ClassCode"].HeaderText = "Class Code";
                dgvEnrollments.Columns["ClassName"].HeaderText = "Class Name";
                dgvEnrollments.Columns["EnrollmentDate"].HeaderText = "Enrolled On";
                dgvEnrollments.Columns["EnrollmentDate"].DefaultCellStyle.Format = "MM/dd/yyyy";
                dgvEnrollments.Columns["Status"].HeaderText = "Status";
                dgvEnrollments.Columns["FinalGrade"].HeaderText = "Final Grade";
                dgvEnrollments.Columns["Remarks"].HeaderText = "Remarks";
            }

            // 6. Update summary label (optional)
            lblStatus.Text = $"Showing {enrollments.Count} active student(s) in {cmbClass.Text}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            cmbFilterStudent.SelectedIndex = -1;
            cmbFilterClass.SelectedIndex = -1;
            LoadEnrollments();
            ClearForm();
        }

        private void dgvEnrollments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvEnrollments.Rows[e.RowIndex];

                _selectedEnrollmentId = Convert.ToInt32(row.Cells["Id"].Value);

                // Set student
                int studentId = Convert.ToInt32(row.Cells["StudentId"].Value);
                cmbStudent.SelectedValue = studentId;

                // Set class
                int classId = Convert.ToInt32(row.Cells["ClassId"].Value);
                cmbClass.SelectedValue = classId;

                // Set enrollment date
                dtpEnrollmentDate.Value = Convert.ToDateTime(row.Cells["EnrollmentDate"].Value);

                // Set status
                string status = row.Cells["Status"].Value.ToString();
                int statusIndex = cmbStatus.FindString(status);
                cmbStatus.SelectedIndex = statusIndex >= 0 ? statusIndex : 0;

                // Set remarks
                txtRemarks.Text = row.Cells["Remarks"].Value?.ToString() ?? "";

                // Update button states
                btnEnroll.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;

                // Disable student and class selection when editing
                cmbStudent.Enabled = false;
                cmbClass.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading enrollment data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedEnrollmentId = 0;
            cmbStudent.SelectedIndex = -1;
            cmbClass.SelectedIndex = -1;
            dtpEnrollmentDate.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;
            txtRemarks.Clear();

            // Reset button states
            btnEnroll.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            // Enable dropdowns
            cmbStudent.Enabled = true;
            cmbClass.Enabled = true;

            // Clear grid selection
            dgvEnrollments.ClearSelection();
        }
    }
}