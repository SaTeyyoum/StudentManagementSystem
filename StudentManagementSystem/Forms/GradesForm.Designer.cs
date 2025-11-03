// GradesForm.Designer.cs
namespace StudentManagementSystem
{
    partial class GradesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelSelection = new System.Windows.Forms.Panel();
            this.btnLoadGrades = new System.Windows.Forms.Button();
            this.cmbClass = new System.Windows.Forms.ComboBox();
            this.lblClass = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnAddGradeItem = new System.Windows.Forms.Button();
            this.btnSaveAll = new System.Windows.Forms.Button();
            this.btnViewSummary = new System.Windows.Forms.Button();
            this.dgvGrades = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEnrollmentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudentId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudentNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStudentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGradeType = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colGradeName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaxScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colGradeDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPercentage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWeightedScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.lblTotalStudents = new System.Windows.Forms.Label();
            this.lblPassedCount = new System.Windows.Forms.Label();
            this.lblFailedCount = new System.Windows.Forms.Label();
            this.lblAverageGrade = new System.Windows.Forms.Label();

            this.panelHeader.SuspendLayout();
            this.panelSelection.SuspendLayout();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).BeginInit();
            this.panelSummary.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(46, 125, 204);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Size = new System.Drawing.Size(1400, 80);  // Wider header

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Text = "Grades Management";

            // panelSelection
            this.panelSelection.BackColor = System.Drawing.Color.White;
            this.panelSelection.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSelection.Controls.Add(this.btnLoadGrades);
            this.panelSelection.Controls.Add(this.cmbClass);
            this.panelSelection.Controls.Add(this.lblClass);
            this.panelSelection.Location = new System.Drawing.Point(20, 100);
            this.panelSelection.Size = new System.Drawing.Size(1360, 80);  // Wider selection panel
            this.panelSelection.Padding = new System.Windows.Forms.Padding(10);

            // lblClass
            this.lblClass.AutoSize = true;
            this.lblClass.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClass.Location = new System.Drawing.Point(20, 18);
            this.lblClass.Text = "Class:";

            // cmbClass
            this.cmbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbClass.Location = new System.Drawing.Point(80, 15);
            this.cmbClass.Size = new System.Drawing.Size(600, 25);  // Wider dropdown

            // btnLoadGrades
            this.btnLoadGrades.BackColor = System.Drawing.Color.FromArgb(46, 125, 204);
            this.btnLoadGrades.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLoadGrades.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLoadGrades.ForeColor = System.Drawing.Color.White;
            this.btnLoadGrades.Location = new System.Drawing.Point(700, 10);  // Adjusted position
            this.btnLoadGrades.Size = new System.Drawing.Size(150, 35);
            this.btnLoadGrades.Text = "Load Grades";
            this.btnLoadGrades.Click += new System.EventHandler(this.btnLoadGrades_Click);

            // panelButtons
            this.panelButtons.Controls.Add(this.btnAddGradeItem);
            this.panelButtons.Controls.Add(this.btnSaveAll);
            this.panelButtons.Controls.Add(this.btnViewSummary);
            this.panelButtons.Location = new System.Drawing.Point(20, 200);
            this.panelButtons.Size = new System.Drawing.Size(1360, 50);  // Wider buttons panel

            // btnSaveAll
            this.btnSaveAll.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnSaveAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveAll.ForeColor = System.Drawing.Color.White;
            this.btnSaveAll.Location = new System.Drawing.Point(10, 10);
            this.btnSaveAll.Size = new System.Drawing.Size(150, 35);
            this.btnSaveAll.Text = "Save All";
            this.btnSaveAll.Click += new System.EventHandler(this.btnSaveAll_Click);

            // btnViewSummary
            this.btnViewSummary.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.btnViewSummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewSummary.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnViewSummary.ForeColor = System.Drawing.Color.White;
            this.btnViewSummary.Location = new System.Drawing.Point(180, 10);
            this.btnViewSummary.Size = new System.Drawing.Size(150, 35);
            this.btnViewSummary.Text = "View Summary";
            this.btnViewSummary.Click += new System.EventHandler(this.btnViewSummary_Click);

            // btnAddGradeItem
            this.btnAddGradeItem.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.btnAddGradeItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddGradeItem.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddGradeItem.ForeColor = System.Drawing.Color.White;
            this.btnAddGradeItem.Location = new System.Drawing.Point(350, 10);
            this.btnAddGradeItem.Size = new System.Drawing.Size(150, 35);
            this.btnAddGradeItem.Text = "Add Grade Item";
            this.btnAddGradeItem.Click += new System.EventHandler(this.btnAddGradeItem_Click);

            // dgvGrades
            this.dgvGrades.AllowUserToAddRows = false;
            this.dgvGrades.AllowUserToDeleteRows = false;
            this.dgvGrades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrades.BackgroundColor = System.Drawing.Color.White;
            this.dgvGrades.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colEnrollmentId, this.colStudentId, this.colStudentNumber, this.colStudentName,
                this.colGradeType, this.colGradeName, this.colScore, this.colMaxScore, this.colWeight,
                this.colGradeDate, this.colRemarks, this.colPercentage, this.colWeightedScore
            });
            this.dgvGrades.Location = new System.Drawing.Point(20, 260);
            this.dgvGrades.Size = new System.Drawing.Size(1000, 400);  // Much larger grid
            this.dgvGrades.TabIndex = 3;
            this.dgvGrades.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvGrades_CellValueChanged);

            // Columns (unchanged, but grid is now wider)
            this.colId.HeaderText = "ID"; this.colId.Name = "colId"; this.colId.Visible = false;
            this.colEnrollmentId.HeaderText = "Enrollment ID"; this.colEnrollmentId.Name = "colEnrollmentId"; this.colEnrollmentId.Visible = false;
            this.colStudentId.HeaderText = "Student ID"; this.colStudentId.Name = "colStudentId"; this.colStudentId.Visible = false;
            this.colStudentNumber.HeaderText = "Student No."; this.colStudentNumber.Name = "colStudentNumber"; this.colStudentNumber.ReadOnly = true;
            this.colStudentName.HeaderText = "Student Name"; this.colStudentName.Name = "colStudentName"; this.colStudentName.ReadOnly = true; this.colStudentName.FillWeight = 150F;
            this.colGradeType.HeaderText = "Type"; this.colGradeType.Name = "colGradeType"; this.colGradeType.Items.AddRange(new object[] { "Quiz", "Assignment", "Midterm", "Final", "Project", "Participation" });
            this.colGradeName.HeaderText = "Name"; this.colGradeName.Name = "colGradeName";
            this.colScore.HeaderText = "Score"; this.colScore.Name = "colScore";
            this.colMaxScore.HeaderText = "Max"; this.colMaxScore.Name = "colMaxScore";
            this.colWeight.HeaderText = "Weight %"; this.colWeight.Name = "colWeight";
            this.colGradeDate.HeaderText = "Date"; this.colGradeDate.Name = "colGradeDate";
            this.colRemarks.HeaderText = "Remarks"; this.colRemarks.Name = "colRemarks";
            this.colPercentage.HeaderText = "%"; this.colPercentage.Name = "colPercentage"; this.colPercentage.ReadOnly = true;
            this.colWeightedScore.HeaderText = "Weighted"; this.colWeightedScore.Name = "colWeightedScore"; this.colWeightedScore.ReadOnly = true;

            // panelSummary
            this.panelSummary.BackColor = System.Drawing.Color.White;
            this.panelSummary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelSummary.Controls.Add(this.lblAverageGrade);
            this.panelSummary.Controls.Add(this.lblFailedCount);
            this.panelSummary.Controls.Add(this.lblPassedCount);
            this.panelSummary.Controls.Add(this.lblTotalStudents);
            this.panelSummary.Controls.Add(this.lblSummaryTitle);
            this.panelSummary.Location = new System.Drawing.Point(1030, 260);  // Adjusted for wider grid
            this.panelSummary.Size = new System.Drawing.Size(350, 400);  // Taller and wider summary
            this.panelSummary.TabIndex = 4;

            // Summary Labels
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.Location = new System.Drawing.Point(20, 20);
            this.lblSummaryTitle.Text = "Class Summary";

            this.lblTotalStudents.AutoSize = true;
            this.lblTotalStudents.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTotalStudents.Location = new System.Drawing.Point(20, 70);
            this.lblTotalStudents.Text = "Students: 0";

            this.lblPassedCount.AutoSize = true;
            this.lblPassedCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPassedCount.ForeColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.lblPassedCount.Location = new System.Drawing.Point(20, 110);
            this.lblPassedCount.Text = "Passed: 0";

            this.lblFailedCount.AutoSize = true;
            this.lblFailedCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblFailedCount.ForeColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.lblFailedCount.Location = new System.Drawing.Point(20, 150);
            this.lblFailedCount.Text = "Failed: 0";

            this.lblAverageGrade.AutoSize = true;
            this.lblAverageGrade.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblAverageGrade.Location = new System.Drawing.Point(20, 190);
            this.lblAverageGrade.Text = "Avg Grade: 0.00";

            // GradesForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.ClientSize = new System.Drawing.Size(1400, 700);  // LARGER FORM SIZE
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.dgvGrades);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelSelection);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "GradesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grades Management";
            this.Load += new System.EventHandler(this.GradesForm_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSelection.ResumeLayout(false);
            this.panelSelection.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvGrades)).EndInit();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelSelection;
        private System.Windows.Forms.Label lblClass;
        private System.Windows.Forms.ComboBox cmbClass;
        private System.Windows.Forms.Button btnLoadGrades;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnSaveAll;
        private System.Windows.Forms.Button btnViewSummary;
        private System.Windows.Forms.Button btnAddGradeItem;
        private System.Windows.Forms.DataGridView dgvGrades;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEnrollmentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudentId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudentNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStudentName;
        private System.Windows.Forms.DataGridViewComboBoxColumn colGradeType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGradeName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaxScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colGradeDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPercentage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWeightedScore;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Label lblTotalStudents;
        private System.Windows.Forms.Label lblPassedCount;
        private System.Windows.Forms.Label lblFailedCount;
        private System.Windows.Forms.Label lblAverageGrade;
    }
}