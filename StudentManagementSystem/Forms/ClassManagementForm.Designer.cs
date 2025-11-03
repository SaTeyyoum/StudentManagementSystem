using Org.BouncyCastle.Tsp;
using StudentManagementSystem;

namespace StudentManagementSystem
{
    partial class ClassManagementForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelForm = new System.Windows.Forms.Panel();
            this.txtAcademicYear = new System.Windows.Forms.TextBox();
            this.lblAcademicYear = new System.Windows.Forms.Label();
            this.cmbSemester = new System.Windows.Forms.ComboBox();
            this.lblSemester = new System.Windows.Forms.Label();
            this.numMaxStudents = new System.Windows.Forms.NumericUpDown();
            this.txtRoom = new System.Windows.Forms.TextBox();
            this.lblRoom = new System.Windows.Forms.Label();
            this.txtSchedule = new System.Windows.Forms.TextBox();
            this.lblSchedule = new System.Windows.Forms.Label();
            this.txtInstructor = new System.Windows.Forms.TextBox();
            this.lblInstructor = new System.Windows.Forms.Label();
            this.txtClassName = new System.Windows.Forms.TextBox();
            this.lblClassName = new System.Windows.Forms.Label();
            this.txtClassCode = new System.Windows.Forms.TextBox();
            this.lblClassCode = new System.Windows.Forms.Label();
            this.lblMaxStudents = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.dgvClasses = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxStudents)).BeginInit();
            this.panelButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClasses)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 80);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(257, 37);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Class Management";
            // 
            // panelForm
            // 
            this.panelForm.BackColor = System.Drawing.Color.White;
            this.panelForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelForm.Location = new System.Drawing.Point(20, 100);
            this.panelForm.Name = "panelForm";
            this.panelForm.Padding = new System.Windows.Forms.Padding(20);
            this.panelForm.Size = new System.Drawing.Size(500, 380);   // enough for 8 rows
            this.panelForm.TabIndex = 1;
            // 
            // -----  CONTROLS  (40 px per row) -----
            const int labelX = 20;
            const int inputX = 150;
            const int startY = 20;
            const int rowH = 40;

            // Class Code
            this.lblClassCode.AutoSize = true;
            this.lblClassCode.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClassCode.Location = new System.Drawing.Point(labelX, startY);
            this.lblClassCode.Name = "lblClassCode";
            this.lblClassCode.Text = "Class Code:";
            this.panelForm.Controls.Add(this.lblClassCode);

            this.txtClassCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtClassCode.Location = new System.Drawing.Point(inputX, startY);
            this.txtClassCode.Size = new System.Drawing.Size(300, 25);
            this.txtClassCode.TabIndex = 0;
            this.panelForm.Controls.Add(this.txtClassCode);

            // Class Name
            this.lblClassName.AutoSize = true;
            this.lblClassName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblClassName.Location = new System.Drawing.Point(labelX, startY + rowH);
            this.lblClassName.Name = "lblClassName";
            this.lblClassName.Text = "Class Name:";
            this.panelForm.Controls.Add(this.lblClassName);

            this.txtClassName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtClassName.Location = new System.Drawing.Point(inputX, startY + rowH);
            this.txtClassName.Size = new System.Drawing.Size(300, 25);
            this.txtClassName.TabIndex = 1;
            this.panelForm.Controls.Add(this.txtClassName);

            // Instructor
            this.lblInstructor.AutoSize = true;
            this.lblInstructor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInstructor.Location = new System.Drawing.Point(labelX, startY + rowH * 2);
            this.lblInstructor.Name = "lblInstructor";
            this.lblInstructor.Text = "Instructor:";
            this.panelForm.Controls.Add(this.lblInstructor);

            this.txtInstructor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtInstructor.Location = new System.Drawing.Point(inputX, startY + rowH * 2);
            this.txtInstructor.Size = new System.Drawing.Size(300, 25);
            this.txtInstructor.TabIndex = 2;
            this.panelForm.Controls.Add(this.txtInstructor);

            // Schedule
            this.lblSchedule.AutoSize = true;
            this.lblSchedule.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSchedule.Location = new System.Drawing.Point(labelX, startY + rowH * 3);
            this.lblSchedule.Name = "lblSchedule";
            this.lblSchedule.Text = "Schedule:";
            this.panelForm.Controls.Add(this.lblSchedule);

            this.txtSchedule.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSchedule.Location = new System.Drawing.Point(inputX, startY + rowH * 3);
            this.txtSchedule.Size = new System.Drawing.Size(300, 25);
            this.txtSchedule.TabIndex = 3;
            this.panelForm.Controls.Add(this.txtSchedule);

            // Room
            this.lblRoom.AutoSize = true;
            this.lblRoom.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRoom.Location = new System.Drawing.Point(labelX, startY + rowH * 4);
            this.lblRoom.Name = "lblRoom";
            this.lblRoom.Text = "Room:";
            this.panelForm.Controls.Add(this.lblRoom);

            this.txtRoom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRoom.Location = new System.Drawing.Point(inputX, startY + rowH * 4);
            this.txtRoom.Size = new System.Drawing.Size(300, 25);
            this.txtRoom.TabIndex = 4;
            this.panelForm.Controls.Add(this.txtRoom);

            // Max Students
            this.lblMaxStudents.AutoSize = true;
            this.lblMaxStudents.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMaxStudents.Location = new System.Drawing.Point(labelX, startY + rowH * 5);
            this.lblMaxStudents.Name = "lblMaxStudents";
            this.lblMaxStudents.Text = "Max Students:";
            this.panelForm.Controls.Add(this.lblMaxStudents);

            this.numMaxStudents.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numMaxStudents.Location = new System.Drawing.Point(inputX, startY + rowH * 5);
            this.numMaxStudents.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numMaxStudents.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMaxStudents.Value = new decimal(new int[] { 30, 0, 0, 0 });
            this.numMaxStudents.Size = new System.Drawing.Size(100, 25);
            this.numMaxStudents.TabIndex = 5;
            this.panelForm.Controls.Add(this.numMaxStudents);

            // Semester
            this.lblSemester.AutoSize = true;
            this.lblSemester.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSemester.Location = new System.Drawing.Point(labelX, startY + rowH * 6);
            this.lblSemester.Name = "lblSemester";
            this.lblSemester.Text = "Semester:";
            this.panelForm.Controls.Add(this.lblSemester);

            this.cmbSemester.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSemester.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSemester.FormattingEnabled = true;
            this.cmbSemester.Items.AddRange(new object[] { "1st Semester", "2nd Semester", "Summer" });
            this.cmbSemester.Location = new System.Drawing.Point(inputX, startY + rowH * 6);
            this.cmbSemester.Size = new System.Drawing.Size(200, 25);
            this.cmbSemester.TabIndex = 6;
            this.panelForm.Controls.Add(this.cmbSemester);

            // Academic Year
            this.lblAcademicYear.AutoSize = true;
            this.lblAcademicYear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAcademicYear.Location = new System.Drawing.Point(labelX, startY + rowH * 7);
            this.lblAcademicYear.Name = "lblAcademicYear";
            this.lblAcademicYear.Text = "Academic Year:";
            this.panelForm.Controls.Add(this.lblAcademicYear);

            this.txtAcademicYear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAcademicYear.Location = new System.Drawing.Point(inputX, startY + rowH * 7);
            this.txtAcademicYear.Size = new System.Drawing.Size(200, 25);
            this.txtAcademicYear.TabIndex = 7;
            this.panelForm.Controls.Add(this.txtAcademicYear);
            // 
            // panelButtons
            // 
            this.panelButtons.BackColor = System.Drawing.Color.White;
            this.panelButtons.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelButtons.Controls.Add(this.btnClear);
            this.panelButtons.Controls.Add(this.btnDelete);
            this.panelButtons.Controls.Add(this.btnUpdate);
            this.panelButtons.Controls.Add(this.btnAdd);
            this.panelButtons.Location = new System.Drawing.Point(20, 500);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(500, 70);
            this.panelButtons.TabIndex = 2;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(149)))), ((int)(((byte)(165)))), ((int)(((byte)(166)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(380, 15);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 40);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(260, 15);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 40);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(126)))), ((int)(((byte)(34)))));
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.Location = new System.Drawing.Point(140, 15);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(100, 40);
            this.btnUpdate.TabIndex = 1;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(20, 15);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 40);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // dgvClasses
            // 
            this.dgvClasses.AllowUserToAddRows = false;
            this.dgvClasses.AllowUserToDeleteRows = false;
            this.dgvClasses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClasses.BackgroundColor = System.Drawing.Color.White;
            this.dgvClasses.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvClasses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvClasses.Location = new System.Drawing.Point(540, 100);
            this.dgvClasses.MultiSelect = false;
            this.dgvClasses.Name = "dgvClasses";
            this.dgvClasses.ReadOnly = true;
            this.dgvClasses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClasses.Size = new System.Drawing.Size(640, 440);
            this.dgvClasses.TabIndex = 3;
            this.dgvClasses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvClasses_CellClick);
            // 
            // ClassManagementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(1200, 580);
            this.Controls.Add(this.dgvClasses);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelForm);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ClassManagementForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Class Management";
            this.Load += new System.EventHandler(this.ClassManagementForm_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelForm.ResumeLayout(false);
            this.panelForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxStudents)).EndInit();
            this.panelButtons.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClasses)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelForm;
        private System.Windows.Forms.TextBox txtClassCode;
        private System.Windows.Forms.Label lblClassCode;
        private System.Windows.Forms.TextBox txtClassName;
        private System.Windows.Forms.Label lblClassName;
        private System.Windows.Forms.TextBox txtInstructor;
        private System.Windows.Forms.Label lblInstructor;
        private System.Windows.Forms.TextBox txtSchedule;
        private System.Windows.Forms.Label lblSchedule;
        private System.Windows.Forms.TextBox txtRoom;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.NumericUpDown numMaxStudents;
        private System.Windows.Forms.Label lblMaxStudents;
        private System.Windows.Forms.ComboBox cmbSemester;
        private System.Windows.Forms.Label lblSemester;
        private System.Windows.Forms.TextBox txtAcademicYear;
        private System.Windows.Forms.Label lblAcademicYear;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DataGridView dgvClasses;
    }
}
