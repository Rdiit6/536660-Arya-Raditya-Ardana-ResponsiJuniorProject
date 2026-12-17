using System;
using System.Windows.Forms;
using Senpro_Responsi_2026_536660.Data;
using Senpro_Responsi_2026_536660.Models;

namespace Senpro_Responsi_2026_536660
{
    public partial class MainForm : Form
    {
        private readonly DeveloperRepository _repository = new DeveloperRepository();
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
            RefreshGrid();
        }

        private void BindProjects()
        {
            var projects = _repository.GetProjects();
            cmbProject.DataSource = projects;
            cmbProject.DisplayMember = nameof(ProjectItem.ProjectName);
            cmbProject.ValueMember = nameof(ProjectItem.IdProject);
        }

        private void RefreshGrid()
        {
            dgvPerformance.DataSource = _repository.GetPerformanceTable();
            if (dgvPerformance.Columns["id_dev"] != null)
                dgvPerformance.Columns["id_dev"].Visible = false;
            if (dgvPerformance.Columns["id_project"] != null)
                dgvPerformance.Columns["id_project"].Visible = false;
        }

        private bool IsInputValid()
        {
            if (string.IsNullOrWhiteSpace(txtDevName.Text))
            {
                MessageBox.Show("Nama developer wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbProject.SelectedValue == null || cmbContractStatus.SelectedItem == null)
            {
                MessageBox.Show("Project dan contract status wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnInsert_Click(object sender, EventArgs e)
        {
            if (!IsInputValid()) return;

            try
            {
                var dev = _repository.CreateDeveloper(
                    0,
                    Convert.ToInt32(cmbProject.SelectedValue),
                    txtDevName.Text,
                    cmbContractStatus.SelectedItem.ToString()!,
                    (int)numFeaturesDone.Value,
                    (int)numBugCount.Value
                );

                _repository.Insert(dev);
                RefreshGrid();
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

            if (!IsInputValid()) return;

            try
            {
                var dev = _repository.CreateDeveloper(
                    _selectedIdDev,
                    Convert.ToInt32(cmbProject.SelectedValue),
                    txtDevName.Text,
                    cmbContractStatus.SelectedItem.ToString()!,
                    (int)numFeaturesDone.Value,
                    (int)numBugCount.Value
                );

                _repository.Update(dev);
                RefreshGrid();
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
                RefreshGrid();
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

            _selectedIdDev = Convert.ToInt32(row.Cells["id_dev"].Value);
            cmbProject.SelectedValue = Convert.ToInt32(row.Cells["id_project"].Value);
            txtDevName.Text = row.Cells["Developer Name"].Value?.ToString() ?? string.Empty;
            cmbContractStatus.SelectedItem = row.Cells["Contract Status"].Value?.ToString() ?? "fulltime";
            numFeaturesDone.Value = Convert.ToDecimal(row.Cells["Completed Features"].Value);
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
    }
}