using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Senpro_Responsi_2026_536660.Data;
using Senpro_Responsi_2026_536660.Models;

namespace Senpro_Responsi_2026_536660
{
    public partial class MainForm : Form
    {
        private const string ConnectionString = "Host=localhost;Port=5432;Database=responsi_junpro_2026_536660;Username=postgres;Password=usti;";
        private readonly DeveloperRepository _repository = new DeveloperRepository(ConnectionString);
        private int _selectedIdDev = 0;

        public MainForm()
        {
            InitializeComponent();
            Load += MainForm_Load;
            btnInsert.Click += BtnInsert_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            dgvPerformance.CellClick += DgvPerformance_CellClick;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbContractStatus.Items.Clear();
            cmbContractStatus.Items.AddRange(new object[] { "fulltime", "freelance" });
            cmbContractStatus.SelectedIndex = 0;

            BindProjects();
            LoadPerformanceGrid();
        }

        private void BindProjects()
        {
            var projects = _repository.GetProjects();
            cmbProject.DataSource = projects;
            cmbProject.DisplayMember = "project_name";
            cmbProject.ValueMember = "id_project";
        }

        private void BtnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                Developer dev = BuildDeveloperFromInputs();
                _repository.Insert(dev);
                LoadPerformanceGrid();
                ResetForm();
                MessageBox.Show("Data developer berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan saat insert: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedIdDev == 0)
            {
                MessageBox.Show("Pilih salah satu baris developer pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Developer dev = BuildDeveloperFromInputs(_selectedIdDev);
                _repository.Update(dev);
                LoadPerformanceGrid();
                ResetForm();
                MessageBox.Show("Data developer berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan saat update: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedIdDev == 0)
            {
                MessageBox.Show("Pilih salah satu baris developer pada tabel terlebih dahulu.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                _repository.Delete(_selectedIdDev);
                LoadPerformanceGrid();
                ResetForm();
                MessageBox.Show("Data developer berhasil dihapus.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Terjadi kesalahan saat delete: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPerformance_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvPerformance.Rows[e.RowIndex];

            _selectedIdDev = Convert.ToInt32(row.Cells["Id"].Value);
            txtDevName.Text = row.Cells["Name"].Value?.ToString() ?? string.Empty;
            cmbContractStatus.SelectedItem = row.Cells["Status"].Value?.ToString() ?? "fulltime";
            numFeaturesDone.Value = Convert.ToDecimal(row.Cells["Features"].Value);
            numBugCount.Value = Convert.ToDecimal(row.Cells["Bugs"].Value);
        }

        private void ResetForm()
        {
            _selectedIdDev = 0;
            txtDevName.Clear();
            numFeaturesDone.Value = 0;
            numBugCount.Value = 0;
            if (cmbProject.Items.Count > 0) cmbProject.SelectedIndex = 0;
            if (cmbContractStatus.Items.Count > 0) cmbContractStatus.SelectedIndex = 0;
        }

        private Developer BuildDeveloperFromInputs(int? existingId = null)
        {
            if (string.IsNullOrWhiteSpace(txtDevName.Text))
                throw new ArgumentException("Please enter a developer name.");

            if (cmbProject.SelectedValue == null || !int.TryParse(cmbProject.SelectedValue.ToString(), out int idProject))
                throw new ArgumentException("Please select a project.");

            string status = (cmbContractStatus.SelectedItem?.ToString() ?? "fulltime").Trim().ToLowerInvariant();
            int features = (int)numFeaturesDone.Value;
            int bugs = (int)numBugCount.Value;

            Developer dev = status == "freelance"
                ? new FreelanceDeveloper()
                : new FulltimeDeveloper();

            if (existingId.HasValue)
                dev.IdDev = existingId.Value;

            dev.IdProject = idProject;
            dev.DevName = txtDevName.Text.Trim();
            dev.ContractStatus = status;
            dev.FeaturesCompleted = features;
            dev.BugCount = bugs;

            return dev;
        }

        private void LoadPerformanceGrid()
        {
            try
            {
                List<Developer> devs = _repository.GetAll();

                var rows = new List<object>();
                foreach (var d in devs)
                {
                    rows.Add(new
                    {
                        Id = d.IdDev,
                        Name = d.DevName,
                        Project = d.ProjectName,
                        Status = d.ContractStatus,
                        Features = d.FeaturesCompleted,
                        Bugs = d.BugCount,
                        Score = d.Score,
                        TotalSalary = d.TotalSalary.ToString("N2")
                    });
                }

                dgvPerformance.DataSource = rows;
                if (dgvPerformance.Columns["Id"] != null)
                    dgvPerformance.Columns["Id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}