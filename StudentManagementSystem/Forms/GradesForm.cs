// GradesForm.cs
using StudentManagementSystem.BLL;
using StudentManagementSystem.DAL;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class GradesForm : Form
    {
        private readonly GradeBLL _gradeBLL = new GradeBLL();
        private readonly EnrollmentBLL _enrollmentBLL = new EnrollmentBLL();
        private readonly ClassBLL _classBLL = new ClassBLL();
        private int _selectedClassId = 0;

        public GradesForm()
        {
            InitializeComponent();
        }

        private void GradesForm_Load(object sender, EventArgs e)
        {
            LoadClasses();
            colId.Visible = colEnrollmentId.Visible = colStudentId.Visible = false;
            colStudentNumber.ReadOnly = colStudentName.ReadOnly = true;
            colPercentage.ReadOnly = colWeightedScore.ReadOnly = true;
        }

        private void LoadClasses()
        {
            var classes = _classBLL.GetAllClasses(out string msg);
            if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cmbClass.DataSource = classes;
            cmbClass.DisplayMember = "ClassName";
            cmbClass.ValueMember = "Id";
        }

        private void btnLoadGrades_Click(object sender, EventArgs e)
        {
            if (cmbClass.SelectedValue == null) return;

            _selectedClassId = (int)cmbClass.SelectedValue;

            // Load only active students
            var enrollments = _enrollmentBLL.GetEnrollmentsByClass(_selectedClassId, "Active", out string err);
            if (!string.IsNullOrEmpty(err))
            {
                MessageBox.Show(err, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (enrollments.Count == 0)
            {
                MessageBox.Show("No active students in this class.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvGrades.Rows.Clear();
                UpdateSummary();
                return;
            }

            // Load all grades for this class
            var grades = _gradeBLL.GetGradesByClass(_selectedClassId, out string gradeErr);
            if (!string.IsNullOrEmpty(gradeErr)) MessageBox.Show(gradeErr, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            dgvGrades.Rows.Clear();

            foreach (var en in enrollments)
            {
                var studentGrades = grades.Where(g => g.EnrollmentId == en.Id).ToList();

                if (studentGrades.Count == 0)
                {
                    // Add default Midterm + Final
                    studentGrades.Add(new Grade
                    {
                        EnrollmentId = en.Id,
                        StudentId = en.StudentId,
                        ClassId = _selectedClassId,
                        GradeType = "Midterm",
                        GradeName = "Midterm Exam",
                        Score = 0,
                        MaxScore = 100,
                        Weight = 40,
                        GradeDate = DateTime.Today,
                        StudentNumber = en.StudentNumber,
                        StudentName = en.StudentName
                    });

                    studentGrades.Add(new Grade
                    {
                        EnrollmentId = en.Id,
                        StudentId = en.StudentId,
                        ClassId = _selectedClassId,
                        GradeType = "Final",
                        GradeName = "Final Exam",
                        Score = 0,
                        MaxScore = 100,
                        Weight = 60,
                        GradeDate = DateTime.Today,
                        StudentNumber = en.StudentNumber,
                        StudentName = en.StudentName
                    });
                }

                foreach (var g in studentGrades)
                {
                    dgvGrades.Rows.Add(
                        g.Id,
                        g.EnrollmentId,
                        g.StudentId,
                        g.StudentNumber,
                        g.StudentName,
                        g.GradeType,
                        g.GradeName,
                        g.Score,
                        g.MaxScore,
                        g.Weight,
                        g.GradeDate.ToShortDateString(),
                        g.Remarks,
                        g.Percentage.ToString("F2"),
                        g.WeightedScore.ToString("F2")
                    );
                }
            }

            UpdateSummary();
        }

        private void btnAddGradeItem_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == 0)
            {
                MessageBox.Show("Load a class first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvGrades.Rows.Add(
                0, 0, 0, "", "", "Quiz", "", 0, 100, 0, DateTime.Today.ToShortDateString(), "", "0.00", "0.00"
            );
        }

        private void btnSaveAll_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == 0) return;

            var gradesToSave = new List<Grade>();

            foreach (DataGridViewRow row in dgvGrades.Rows)
            {
                if (row.IsNewRow) continue;

                var grade = new Grade
                {
                    Id = Convert.ToInt32(row.Cells["colId"].Value),
                    EnrollmentId = Convert.ToInt32(row.Cells["colEnrollmentId"].Value),
                    StudentId = Convert.ToInt32(row.Cells["colStudentId"].Value),
                    ClassId = _selectedClassId,
                    GradeType = row.Cells["colGradeType"].Value?.ToString() ?? "Quiz",
                    GradeName = row.Cells["colGradeName"].Value?.ToString() ?? "",
                    Score = Convert.ToDecimal(row.Cells["colScore"].Value ?? 0),
                    MaxScore = Convert.ToDecimal(row.Cells["colMaxScore"].Value ?? 100),
                    Weight = Convert.ToDecimal(row.Cells["colWeight"].Value ?? 0),
                    GradeDate = DateTime.Parse(row.Cells["colGradeDate"].Value?.ToString() ?? DateTime.Today.ToString()),
                    Remarks = row.Cells["colRemarks"].Value?.ToString() ?? ""
                };

                gradesToSave.Add(grade);
            }

            bool success = true;
            string msg = "";

            foreach (var g in gradesToSave)
            {
                if (g.Id == 0)
                    success &= _gradeBLL.AddGrade(g, out msg);
                else
                    success &= _gradeBLL.UpdateGrade(g, out msg);
            }

            if (success)
            {
                // Update final grade per enrollment
                var summaries = _gradeBLL.GetGradeSummaryByClass(_selectedClassId, out _);
                foreach (var s in summaries)
                {
                    _gradeBLL.UpdateFinalGrade(s.EnrollmentId ?? 0, s.AverageScore, out _);
                }

                MessageBox.Show("Grades saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnLoadGrades.PerformClick();
            }
            else
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnViewSummary_Click(object sender, EventArgs e)
        {
            if (_selectedClassId == 0) return;

            var summaries = _gradeBLL.GetGradeSummaryByClass(_selectedClassId, out string msg);
            if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var sb = new System.Text.StringBuilder($"Grade Summary - {cmbClass.Text}\n\n");
            foreach (var s in summaries)
            {
                string status = s.AverageScore >= 75 ? "PASSED" : "FAILED";
                sb.AppendLine($"{s.StudentName} ({s.StudentNumber})");
                sb.AppendLine($"  Final Grade: {s.AverageScore:F2}% → {status}");
                sb.AppendLine();
            }
            MessageBox.Show(sb.ToString(), "Summary", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateSummary()
        {
            var summaries = _gradeBLL.GetGradeSummaryByClass(_selectedClassId, out _);
            int total = summaries.Count;
            int passed = summaries.Count(s => s.AverageScore >= 75);
            int failed = total - passed;
            double avg = summaries.Any() ? summaries.Average(s => (double)s.AverageScore) : 0;

            lblTotalStudents.Text = $"Students: {total}";
            lblPassedCount.Text = $"Passed: {passed}";
            lblFailedCount.Text = $"Failed: {failed}";
            lblAverageGrade.Text = $"Avg Grade: {avg:F2}%";
        }

        private void dgvGrades_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvGrades.Rows[e.RowIndex];
            if (e.ColumnIndex == dgvGrades.Columns["colScore"].Index ||
                e.ColumnIndex == dgvGrades.Columns["colMaxScore"].Index ||
                e.ColumnIndex == dgvGrades.Columns["colWeight"].Index)
            {
                decimal score = Convert.ToDecimal(row.Cells["colScore"].Value ?? 0);
                decimal max = Convert.ToDecimal(row.Cells["colMaxScore"].Value ?? 100);
                decimal weight = Convert.ToDecimal(row.Cells["colWeight"].Value ?? 0);

                decimal pct = max > 0 ? (score / max) * 100 : 0;
                decimal weighted = (pct / 100) * weight;

                row.Cells["colPercentage"].Value = pct.ToString("F2");
                row.Cells["colWeightedScore"].Value = weighted.ToString("F2");
            }
        }
    }
}