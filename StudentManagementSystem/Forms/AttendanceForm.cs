using StudentManagementSystem.BLL;
using StudentManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentManagementSystem
{
    public partial class AttendanceForm : Form
    {
        private readonly AttendanceBLL _attendanceBLL;
        private readonly ClassBLL _classBLL;
        private readonly EnrollmentBLL _enrollmentBLL;

        public AttendanceForm()
        {
            InitializeComponent();

            _attendanceBLL = new AttendanceBLL();
            _classBLL = new ClassBLL();
            _enrollmentBLL = new EnrollmentBLL();
        }

        #region Form Events

        private void AttendanceForm_Load(object sender, EventArgs e)
        {
            LoadClasses();                     // fill combo-box with class names
            dtpAttendanceDate.Value = DateTime.Today;

            // hide internal ID columns
            colStudentId.Visible = false;
            colEnrollmentId.Visible = false;

            // populate status combo column
            //colStatus.Items.AddRange(new object[] { "Present", "Absent", "Late", "Excused" });
        }

        #endregion

        #region Private Helpers

        /// <summary>
        /// Loads all classes into cmbClass.
        /// DisplayMember = ClassName (what the user sees)
        /// ValueMember   = Id        (what we use for queries)
        /// </summary>
        private void LoadClasses()
        {
            var classes = _classBLL.GetAllClasses(out string msg);
            if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show(msg, "Error loading classes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            cmbClass.DataSource = classes;
            cmbClass.DisplayMember = nameof(Class.ClassName);   // <-- show class name
            cmbClass.ValueMember = nameof(Class.Id);          // <-- internal id
        }

        /// <summary>
        /// Recalculates the counts shown in the right-hand summary panel.
        /// </summary>
        private void UpdateSummary()
        {
            int total = dgvAttendance.Rows.Count;
            int present = 0, absent = 0, late = 0;

            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                if (row.IsNewRow) continue;

                string status = row.Cells[colStatus.Name].Value?.ToString() ?? string.Empty;
                switch (status)
                {
                    case "Present": present++; break;
                    case "Absent": absent++; break;
                    case "Late": late++; break;
                }
            }

            lblTotalStudents.Text = $"Total Students: {total}";
            lblPresentCount.Text = $"Present: {present}";
            lblAbsentCount.Text = $"Absent: {absent}";
            lblLateCount.Text = $"Late: {late}";
        }

        #endregion

        #region Button Click Handlers

        private void btnLoadStudents_Click(object sender, EventArgs e)
        {
            if (cmbClass.SelectedValue == null)
            {
                MessageBox.Show("Please select a class.", "No Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int classId = Convert.ToInt32(cmbClass.SelectedValue);
            DateTime selectedDate = dtpAttendanceDate.Value.Date;

            // 1. Try to fetch existing attendance for the selected date
            var attendanceList = _attendanceBLL.GetAttendanceByClassAndDate(classId, selectedDate, out string msg);

            if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show(msg, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. If no attendance yet, pull **only active** enrollments
            if (attendanceList.Count == 0)
            {
                // Pass status filter: only "Active"
                var enrollments = _enrollmentBLL.GetEnrollmentsByClass(classId, "Active", out msg);

                if (!string.IsNullOrEmpty(msg))
                {
                    MessageBox.Show(msg, "Enrollment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (enrollments.Count == 0)
                {
                    MessageBox.Show("No active students are enrolled in the selected class.", "Empty Class",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                attendanceList = new List<Attendance>();
                foreach (var en in enrollments)
                {
                    attendanceList.Add(new Attendance
                    {
                        EnrollmentId = en.Id,
                        StudentId = en.StudentId,
                        ClassId = classId,
                        AttendanceDate = selectedDate,
                        Status = "Present",
                        Remarks = string.Empty,
                        StudentNumber = en.StudentNumber,
                        StudentName = en.StudentName,
                        ClassCode = en.ClassCode,
                        ClassName = en.ClassName
                    });
                }
            }
            else
            {
                // Even if attendance exists, filter out non-active students from display
                // (in case someone dropped out after attendance was taken)
                var activeEnrollments = _enrollmentBLL.GetEnrollmentsByClass(classId, "Active", out msg);
                if (string.IsNullOrEmpty(msg))
                {
                    var activeStudentIds = new HashSet<int>(activeEnrollments.Select(e => e.StudentId));
                    attendanceList = attendanceList.Where(a => activeStudentIds.Contains(a.StudentId)).ToList();
                }
            }

            // Populate the grid
            dgvAttendance.Rows.Clear();
            foreach (var att in attendanceList)
            {
                dgvAttendance.Rows.Add(
                    att.StudentId,
                    att.EnrollmentId,
                    att.StudentNumber,
                    att.StudentName,
                    att.Status,
                    att.Remarks
                );
            }

            UpdateSummary();
        }

        private void btnSaveAttendance_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.Rows.Count == 0)
            {
                MessageBox.Show("There is no attendance data to save.", "Empty Grid",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var list = new List<Attendance>();
            foreach (DataGridViewRow row in dgvAttendance.Rows)
            {
                if (row.IsNewRow) continue;

                list.Add(new Attendance
                {
                    EnrollmentId = Convert.ToInt32(row.Cells[colEnrollmentId.Name].Value),
                    StudentId = Convert.ToInt32(row.Cells[colStudentId.Name].Value),
                    ClassId = Convert.ToInt32(cmbClass.SelectedValue),
                    AttendanceDate = dtpAttendanceDate.Value.Date,
                    Status = row.Cells[colStatus.Name].Value?.ToString() ?? "Present",
                    Remarks = row.Cells[colRemarks.Name].Value?.ToString() ?? string.Empty
                });
            }

            bool ok = _attendanceBLL.SaveAttendanceBatch(list, out string msg);
            MessageBox.Show(msg,
                ok ? "Success" : "Error",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (ok) btnLoadStudents.PerformClick();   // refresh after save
        }

        private void btnViewHistory_Click(object sender, EventArgs e)
        {
            if (cmbClass.SelectedValue == null)
            {
                MessageBox.Show("Select a class first.", "No Class", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int classId = Convert.ToInt32(cmbClass.SelectedValue);
            var summary = _attendanceBLL.GetAttendanceSummaryByClass(classId, out string msg);

            if (!string.IsNullOrEmpty(msg))
            {
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (summary.Count == 0)
            {
                MessageBox.Show("No attendance history for this class.", "Empty",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var sb = new System.Text.StringBuilder($"Attendance Summary – {cmbClass.Text}\n\n");
            foreach (var s in summary)
            {
                sb.AppendLine($"{s.StudentName} ({s.StudentNumber})");
                sb.AppendLine($"  Sessions: {s.TotalSessions}");
                sb.AppendLine($"  Present: {s.PresentCount} | Absent: {s.AbsentCount} | Late: {s.LateCount}");
                sb.AppendLine($"  Attendance: {s.AttendancePercentage:F2}%\n");
            }

            MessageBox.Show(sb.ToString(), "History", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion
    }
}