using System;
using System.Drawing;
using System.Windows.Forms;

namespace Senpro_Responsi_2026_536660
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private Panel pnlSidebar = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private Panel pnlFormCard = null!;
        private Label lblSectionInput = null!;
        private Label lblDevName = null!;
        private TextBox txtDevName = null!;
        private Label lblProject = null!;
        private ComboBox cmbProject = null!;
        private Label lblContractStatus = null!;
        private ComboBox cmbContractStatus = null!;
        private Label lblFeaturesDone = null!;
        private NumericUpDown numFeaturesDone = null!;
        private Label lblBugCount = null!;
        private NumericUpDown numBugCount = null!;
        private Button btnInsert = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Panel pnlGridCard = null!;
        private Label lblSectionList = null!;
        private DataGridView dgvPerformance = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            lblBrandTitle = new Label();
            lblBrandSubtitle = new Label();
            pnlFormCard = new Panel();
            lblSectionInput = new Label();
            lblDevName = new Label();
            txtDevName = new TextBox();
            lblProject = new Label();
            cmbProject = new ComboBox();
            lblContractStatus = new Label();
            cmbContractStatus = new ComboBox();
            lblFeaturesDone = new Label();
            numFeaturesDone = new NumericUpDown();
            lblBugCount = new Label();
            numBugCount = new NumericUpDown();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            pnlGridCard = new Panel();
            lblSectionList = new Label();
            dgvPerformance = new DataGridView();

            pnlSidebar.SuspendLayout();
            pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numFeaturesDone).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBugCount).BeginInit();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPerformance).BeginInit();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(23, 37, 84);
            pnlSidebar.Controls.Add(lblBrandSubtitle);
            pnlSidebar.Controls.Add(lblBrandTitle);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(210, 660);
            pnlSidebar.TabIndex = 0;

            // lblBrandTitle
            lblBrandTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.White;
            lblBrandTitle.Location = new Point(20, 28);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(170, 60);
            lblBrandTitle.TabIndex = 0;
            lblBrandTitle.Text = "Dev Performance Tracker";

            // lblBrandSubtitle
            lblBrandSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblBrandSubtitle.ForeColor = Color.FromArgb(147, 197, 253);
            lblBrandSubtitle.Location = new Point(20, 96);
            lblBrandSubtitle.Name = "lblBrandSubtitle";
            lblBrandSubtitle.Size = new Size(170, 48);
            lblBrandSubtitle.TabIndex = 1;
            lblBrandSubtitle.Text = "Fulltime & Freelance Monitoring";

            // pnlFormCard
            pnlFormCard.BackColor = Color.White;
            pnlFormCard.Controls.Add(lblSectionInput);
            pnlFormCard.Controls.Add(lblDevName);
            pnlFormCard.Controls.Add(txtDevName);
            pnlFormCard.Controls.Add(lblProject);
            pnlFormCard.Controls.Add(cmbProject);
            pnlFormCard.Controls.Add(lblContractStatus);
            pnlFormCard.Controls.Add(cmbContractStatus);
            pnlFormCard.Controls.Add(lblFeaturesDone);
            pnlFormCard.Controls.Add(numFeaturesDone);
            pnlFormCard.Controls.Add(lblBugCount);
            pnlFormCard.Controls.Add(numBugCount);
            pnlFormCard.Controls.Add(btnInsert);
            pnlFormCard.Controls.Add(btnUpdate);
            pnlFormCard.Controls.Add(btnDelete);
            pnlFormCard.Location = new Point(230, 18);
            pnlFormCard.Name = "pnlFormCard";
            pnlFormCard.Size = new Size(770, 225);
            pnlFormCard.TabIndex = 1;

            // lblSectionInput
            lblSectionInput.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSectionInput.ForeColor = Color.FromArgb(30, 41, 59);
            lblSectionInput.Location = new Point(18, 14);
            lblSectionInput.Name = "lblSectionInput";
            lblSectionInput.Size = new Size(250, 24);
            lblSectionInput.TabIndex = 0;
            lblSectionInput.Text = "Developer & Performance Input";

            // lblDevName
            lblDevName.Font = new Font("Segoe UI", 9.5F);
            lblDevName.ForeColor = Color.FromArgb(51, 65, 85);
            lblDevName.Location = new Point(18, 50);
            lblDevName.Name = "lblDevName";
            lblDevName.Size = new Size(130, 20);
            lblDevName.TabIndex = 1;
            lblDevName.Text = "Developer Name";

            // txtDevName
            txtDevName.BackColor = Color.FromArgb(248, 250, 252);
            txtDevName.Font = new Font("Segoe UI", 9.5F);
            txtDevName.Location = new Point(18, 72);
            txtDevName.Name = "txtDevName";
            txtDevName.Size = new Size(230, 24);
            txtDevName.TabIndex = 2;

            // lblProject
            lblProject.Font = new Font("Segoe UI", 9.5F);
            lblProject.ForeColor = Color.FromArgb(51, 65, 85);
            lblProject.Location = new Point(270, 50);
            lblProject.Name = "lblProject";
            lblProject.Size = new Size(130, 20);
            lblProject.TabIndex = 3;
            lblProject.Text = "Select Project";

            // cmbProject
            cmbProject.BackColor = Color.FromArgb(248, 250, 252);
            cmbProject.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProject.Font = new Font("Segoe UI", 9.5F);
            cmbProject.FormattingEnabled = true;
            cmbProject.Location = new Point(270, 72);
            cmbProject.Name = "cmbProject";
            cmbProject.Size = new Size(240, 25);
            cmbProject.TabIndex = 4;

            // lblContractStatus
            lblContractStatus.Font = new Font("Segoe UI", 9.5F);
            lblContractStatus.ForeColor = Color.FromArgb(51, 65, 85);
            lblContractStatus.Location = new Point(532, 50);
            lblContractStatus.Name = "lblContractStatus";
            lblContractStatus.Size = new Size(140, 20);
            lblContractStatus.TabIndex = 5;
            lblContractStatus.Text = "Contract Status";

            // cmbContractStatus
            cmbContractStatus.BackColor = Color.FromArgb(248, 250, 252);
            cmbContractStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbContractStatus.Font = new Font("Segoe UI", 9.5F);
            cmbContractStatus.FormattingEnabled = true;
            cmbContractStatus.Location = new Point(532, 72);
            cmbContractStatus.Name = "cmbContractStatus";
            cmbContractStatus.Size = new Size(215, 25);
            cmbContractStatus.TabIndex = 6;

            // lblFeaturesDone
            lblFeaturesDone.Font = new Font("Segoe UI", 9.5F);
            lblFeaturesDone.ForeColor = Color.FromArgb(51, 65, 85);
            lblFeaturesDone.Location = new Point(18, 112);
            lblFeaturesDone.Name = "lblFeaturesDone";
            lblFeaturesDone.Size = new Size(150, 20);
            lblFeaturesDone.TabIndex = 7;
            lblFeaturesDone.Text = "Features Completed";

            // numFeaturesDone
            numFeaturesDone.BackColor = Color.FromArgb(248, 250, 252);
            numFeaturesDone.Font = new Font("Segoe UI", 9.5F);
            numFeaturesDone.Location = new Point(18, 134);
            numFeaturesDone.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numFeaturesDone.Name = "numFeaturesDone";
            numFeaturesDone.Size = new Size(130, 24);
            numFeaturesDone.TabIndex = 8;

            // lblBugCount
            lblBugCount.Font = new Font("Segoe UI", 9.5F);
            lblBugCount.ForeColor = Color.FromArgb(51, 65, 85);
            lblBugCount.Location = new Point(170, 112);
            lblBugCount.Name = "lblBugCount";
            lblBugCount.Size = new Size(110, 20);
            lblBugCount.TabIndex = 9;
            lblBugCount.Text = "Bug Count";

            // numBugCount
            numBugCount.BackColor = Color.FromArgb(248, 250, 252);
            numBugCount.Font = new Font("Segoe UI", 9.5F);
            numBugCount.Location = new Point(170, 134);
            numBugCount.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numBugCount.Name = "numBugCount";
            numBugCount.Size = new Size(130, 24);
            numBugCount.TabIndex = 10;

            // btnInsert
            btnInsert.BackColor = Color.FromArgb(16, 185, 129);
            btnInsert.FlatAppearance.BorderSize = 0;
            btnInsert.FlatStyle = FlatStyle.Flat;
            btnInsert.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnInsert.ForeColor = Color.White;
            btnInsert.Location = new Point(360, 172);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(120, 36);
            btnInsert.TabIndex = 11;
            btnInsert.Text = "INSERT";
            btnInsert.UseVisualStyleBackColor = false;

            // btnUpdate
            btnUpdate.BackColor = Color.FromArgb(37, 99, 235);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(492, 172);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 36);
            btnUpdate.TabIndex = 12;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;

            // btnDelete
            btnDelete.BackColor = Color.FromArgb(225, 29, 72);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(624, 172);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(123, 36);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "DELETE";
            btnDelete.UseVisualStyleBackColor = false;

            // pnlGridCard
            pnlGridCard.BackColor = Color.White;
            pnlGridCard.Controls.Add(lblSectionList);
            pnlGridCard.Controls.Add(dgvPerformance);
            pnlGridCard.Location = new Point(230, 258);
            pnlGridCard.Name = "pnlGridCard";
            pnlGridCard.Size = new Size(770, 382);
            pnlGridCard.TabIndex = 2;

            // lblSectionList
            lblSectionList.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSectionList.ForeColor = Color.FromArgb(30, 41, 59);
            lblSectionList.Location = new Point(18, 14);
            lblSectionList.Name = "lblSectionList";
            lblSectionList.Size = new Size(250, 24);
            lblSectionList.TabIndex = 0;
            lblSectionList.Text = "Team Performance List";

            // dgvPerformance
            dgvPerformance.AllowUserToAddRows = false;
            dgvPerformance.AllowUserToDeleteRows = false;
            dgvPerformance.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(239, 246, 255);
            dgvPerformance.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPerformance.BackgroundColor = Color.White;
            dgvPerformance.BorderStyle = BorderStyle.None;
            dgvPerformance.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 58, 138);
            dgvPerformance.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPerformance.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvPerformance.ColumnHeadersHeight = 34;
            dgvPerformance.DefaultCellStyle.BackColor = Color.White;
            dgvPerformance.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvPerformance.DefaultCellStyle.ForeColor = Color.FromArgb(15, 23, 42);
            dgvPerformance.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgvPerformance.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvPerformance.EnableHeadersVisualStyles = false;
            dgvPerformance.Location = new Point(18, 46);
            dgvPerformance.MultiSelect = false;
            dgvPerformance.Name = "dgvPerformance";
            dgvPerformance.ReadOnly = true;
            dgvPerformance.RowHeadersVisible = false;
            dgvPerformance.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPerformance.Size = new Size(734, 320);
            dgvPerformance.TabIndex = 1;

            // MainForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1020, 660);
            Controls.Add(pnlGridCard);
            Controls.Add(pnlFormCard);
            Controls.Add(pnlSidebar);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Developer Team Performance Tracker";

            pnlSidebar.ResumeLayout(false);
            pnlFormCard.ResumeLayout(false);
            pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numFeaturesDone).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBugCount).EndInit();
            pnlGridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPerformance).EndInit();
            ResumeLayout(false);
        }
    }
}