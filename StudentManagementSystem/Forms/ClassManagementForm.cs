using System;
using System.Windows.Forms;
using StudentManagementSystem.BLL;
using StudentManagementSystem.Models;

namespace StudentManagementSystem
{
    public partial class ClassManagementForm : Form
    {
        private readonly ClassBLL _classBLL;
        private int _selectedClassId = 0;

        public ClassManagementForm()
        {
            InitializeComponent();
            _classBLL = new ClassBLL();
        }

        private void ClassManagementForm_Load(object sender, EventArgs e)
        {
            LoadClasses();
            ConfigureDataGridView();
            SetDefaultValues();
        }

        private void SetDefaultValues()
        {
            cmbSemester.SelectedIndex = 0;
            txtAcademicYear.Text = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Year + 1).ToString();
        }

        private void ConfigureDataGridView()
        {
            dgvClasses.AutoGenerateColumns = true;
            dgvClasses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClasses.EnableHeadersVisualStyles = false;
            dgvClasses.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            dgvClasses.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvClasses.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dgvClasses.ColumnHeadersHeight = 40;
            dgvClasses.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(240, 244, 247);
        }

        private void LoadClasses()
        {
            var classes = _classBLL.GetAllClasses(out string errorMessage);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dgvClasses.DataSource = classes;

            // Format columns
            if (dgvClasses.Columns.Count > 0)
            {
                dgvClasses.Columns["Id"].Visible = false;
                dgvClasses.Columns["ClassCode"].HeaderText = "Class Code";
                dgvClasses.Columns["ClassName"].HeaderText = "Class Name";
                dgvClasses.Columns["InstructorName"].HeaderText = "Instructor";
                dgvClasses.Columns["Schedule"].HeaderText = "Schedule";
                dgvClasses.Columns["Room"].HeaderText = "Room";
                dgvClasses.Columns["MaxStudents"].HeaderText = "Capacity";
                dgvClasses.Columns["MaxStudents"].Width = 80;
                dgvClasses.Columns["EnrolledCount"].HeaderText = "Enrolled";
                dgvClasses.Columns["EnrolledCount"].Width = 80;
                dgvClasses.Columns["Semester"].HeaderText = "Semester";
                dgvClasses.Columns["AcademicYear"].HeaderText = "Year";
                dgvClasses.Columns["IsActive"].HeaderText = "Active";
                dgvClasses.Columns["IsActive"].Width = 60;

                // Hide additional properties
                if (dgvClasses.Columns.Contains("Description"))
                    dgvClasses.Columns["Description"].Visible = false;
                if (dgvClasses.Columns.Contains("AvailableSlots"))
                    dgvClasses.Columns["AvailableSlots"].Visible = false;
                if (dgvClasses.Columns.Contains("IsFull"))
                    dgvClasses.Columns["IsFull"].Visible = false;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var classObj = new Class
            {
                ClassCode = txtClassCode.Text.Trim(),
                ClassName = txtClassName.Text.Trim(),
                InstructorName = txtInstructor.Text.Trim(),
                Schedule = txtSchedule.Text.Trim(),
                Room = txtRoom.Text.Trim(),
                MaxStudents = (int)numMaxStudents.Value,
                Semester = cmbSemester.SelectedItem?.ToString() ?? "1st Semester",
                AcademicYear = txtAcademicYear.Text.Trim(),
                IsActive = true
            };

            if (_classBLL.AddClass(classObj, out string message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
                ClearForm();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == 0)
            {
                MessageBox.Show("Please select a class to update.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show("Are you sure you want to update this class?",
                "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirmResult != DialogResult.Yes)
                return;

            var classObj = new Class
            {
                Id = _selectedClassId,
                ClassCode = txtClassCode.Text.Trim(),
                ClassName = txtClassName.Text.Trim(),
                InstructorName = txtInstructor.Text.Trim(),
                Schedule = txtSchedule.Text.Trim(),
                Room = txtRoom.Text.Trim(),
                MaxStudents = (int)numMaxStudents.Value,
                Semester = cmbSemester.SelectedItem?.ToString() ?? "1st Semester",
                AcademicYear = txtAcademicYear.Text.Trim(),
                IsActive = true
            };

            if (_classBLL.UpdateClass(classObj, out string message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
                ClearForm();
            }
            else
            {
                MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == 0)
            {
                MessageBox.Show("Please select a class to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmResult = MessageBox.Show(
                $"Are you sure you want to delete class {txtClassCode.Text}?\n\nThis will also delete all enrollments, attendance, and grades associated with this class!",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirmResult != DialogResult.Yes)
                return;

            if (_classBLL.DeleteClass(_selectedClassId, out string message))
            {
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadClasses();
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

        private void dgvClasses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            try
            {
                DataGridViewRow row = dgvClasses.Rows[e.RowIndex];

                _selectedClassId = Convert.ToInt32(row.Cells["Id"].Value);
                txtClassCode.Text = row.Cells["ClassCode"].Value.ToString();
                txtClassName.Text = row.Cells["ClassName"].Value.ToString();
                txtInstructor.Text = row.Cells["InstructorName"].Value.ToString();
                txtSchedule.Text = row.Cells["Schedule"].Value.ToString();
                txtRoom.Text = row.Cells["Room"].Value?.ToString() ?? "";
                numMaxStudents.Value = Convert.ToInt32(row.Cells["MaxStudents"].Value);

                string semester = row.Cells["Semester"].Value.ToString() ?? "1st Semester";
                int index = cmbSemester.FindString(semester);
                cmbSemester.SelectedIndex = index >= 0 ? index : 0;

                txtAcademicYear.Text = row.Cells["AcademicYear"].Value.ToString();

                // Update button states
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading class data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedClassId = 0;
            txtClassCode.Clear();
            txtClassName.Clear();
            txtInstructor.Clear();
            txtSchedule.Clear();
            txtRoom.Clear();
            numMaxStudents.Value = 30;
            cmbSemester.SelectedIndex = 0;
            txtAcademicYear.Text = DateTime.Now.Year.ToString() + "-" + (DateTime.Now.Year + 1).ToString();

            // Reset button states
            btnAdd.Enabled = true;
            btnUpdate.Enabled = true;
            btnDelete.Enabled = true;

            // Clear grid selection
            dgvClasses.ClearSelection();
        }
    }
}