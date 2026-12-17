using System;
using System.Collections.Generic;
using System.Data;
using Npgsql;
using Senpro_Responsi_2026_536660.Models;

namespace Senpro_Responsi_2026_536660.Data
{
    public class DeveloperRepository
    {
        private readonly string _connectionString;

        public DeveloperRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private static Developer CreateDeveloperInstance(string contractStatus)
        {
            string normalized = (contractStatus ?? string.Empty).Trim().ToLowerInvariant();
            return normalized == "freelance"
                ? new FreelanceDeveloper()
                : new FulltimeDeveloper();
        }

        public List<Developer> GetAll()
        {
            var result = new List<Developer>();

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT * FROM fn_get_developers();", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string status = reader["contract_status"]?.ToString() ?? "fulltime";
                        Developer dev = CreateDeveloperInstance(status);

                        dev.IdDev = Convert.ToInt32(reader["id_dev"]);
                        dev.IdProject = Convert.ToInt32(reader["id_project"]);
                        dev.ProjectName = reader["project_name"]?.ToString() ?? string.Empty;
                        dev.DevName = reader["dev_name"]?.ToString() ?? string.Empty;
                        dev.ContractStatus = status;
                        dev.FeaturesCompleted = Convert.ToInt32(reader["features_completed"]);
                        dev.BugCount = Convert.ToInt32(reader["bug_count"]);

                        result.Add(dev);
                    }
                }
            }

            return result;
        }

        public DataTable GetProjects()
        {
            var dt = new DataTable();

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT id_project, project_name, budget FROM project ORDER BY project_name;", conn))
                using (var adapter = new NpgsqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }

        public int Insert(Developer dev)
        {
            List<Developer> existing = GetAll();
            decimal otherSalary = 0m;
            foreach (var item in existing)
            {
                if (item.IdProject == dev.IdProject)
                {
                    otherSalary += item.TotalSalary;
                }
            }

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "SELECT fn_insert_developer(@p_id_project, @p_dev_name, @p_contract_status, @p_features_completed, @p_bug_count, @p_new_salary, @p_current_other_salary);",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@p_id_project", dev.IdProject);
                    cmd.Parameters.AddWithValue("@p_dev_name", dev.DevName);
                    cmd.Parameters.AddWithValue("@p_contract_status", dev.ContractStatus);
                    cmd.Parameters.AddWithValue("@p_features_completed", dev.FeaturesCompleted);
                    cmd.Parameters.AddWithValue("@p_bug_count", dev.BugCount);
                    cmd.Parameters.AddWithValue("@p_new_salary", dev.TotalSalary);
                    cmd.Parameters.AddWithValue("@p_current_other_salary", otherSalary);

                    object scalar = cmd.ExecuteScalar();
                    return scalar == null || scalar == DBNull.Value ? 0 : Convert.ToInt32(scalar);
                }
            }
        }

        public void Update(Developer dev)
        {
            List<Developer> existing = GetAll();
            decimal otherSalary = 0m;
            foreach (var item in existing)
            {
                if (item.IdProject == dev.IdProject && item.IdDev != dev.IdDev)
                {
                    otherSalary += item.TotalSalary;
                }
            }

            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand(
                    "SELECT fn_update_developer(@p_id_dev, @p_id_project, @p_dev_name, @p_contract_status, @p_features_completed, @p_bug_count, @p_new_salary, @p_current_other_salary);",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@p_id_dev", dev.IdDev);
                    cmd.Parameters.AddWithValue("@p_id_project", dev.IdProject);
                    cmd.Parameters.AddWithValue("@p_dev_name", dev.DevName);
                    cmd.Parameters.AddWithValue("@p_contract_status", dev.ContractStatus);
                    cmd.Parameters.AddWithValue("@p_features_completed", dev.FeaturesCompleted);
                    cmd.Parameters.AddWithValue("@p_bug_count", dev.BugCount);
                    cmd.Parameters.AddWithValue("@p_new_salary", dev.TotalSalary);
                    cmd.Parameters.AddWithValue("@p_current_other_salary", otherSalary);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int idDev)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new NpgsqlCommand("SELECT fn_delete_developer(@p_id_dev);", conn))
                {
                    cmd.Parameters.AddWithValue("@p_id_dev", idDev);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}