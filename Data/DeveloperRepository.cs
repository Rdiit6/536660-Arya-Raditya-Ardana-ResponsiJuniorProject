using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;
using Senpro_Responsi_2026_536660.Models;

namespace Senpro_Responsi_2026_536660.Data
{
    internal class DeveloperRepository
    {
        public Developer CreateDeveloper(
            int idDev,
            int idProject,
            string devName,
            string contractStatus,
            int featuresCompleted,
            int bugCount)
        {
            Developer developer = contractStatus.ToLower() == "freelance"
                ? new FreelanceDeveloper()
                : new FulltimeDeveloper();

            developer.IdDev = idDev;
            developer.IdProject = idProject;
            developer.DevName = devName;
            developer.FeaturesCompleted = featuresCompleted;
            developer.BugCount = bugCount;
            return developer;
        }
        public List<ProjectItem> GetProjects()
        {
            var projects = new List<ProjectItem>();
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string query = "SELECT id_project, project_name, client, budget FROM project ORDER BY id_project;";
            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                projects.Add(new ProjectItem
                {
                    IdProject = reader.GetInt32(0),
                    ProjectName = reader.GetString(1),
                    Client = reader.GetString(2),
                    Budget = reader.GetInt64(3)
                });
            }

            return projects;
        }

        public DataTable GetPerformanceTable()
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string query = @"
                SELECT
                    d.id_dev,
                    d.id_project,
                    d.dev_name AS ""Developer Name"",
                    d.contract_status AS ""Contract Status"",
                    p.project_name AS ""Project Name"",
                    d.features_completed AS ""Completed Features"",
                    d.bug_count AS ""Bugs""
                FROM developer d
                INNER JOIN project p ON d.id_project = p.id_project
                ORDER BY d.id_dev ASC;";

            using var cmd = new NpgsqlCommand(query, conn);
            using var adapter = new NpgsqlDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public void Insert(Developer dev)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string query = @"
                INSERT INTO developer (id_project, dev_name, contract_status, features_completed, bug_count)
                VALUES (@id_project, @dev_name, @contract_status, @features_completed, @bug_count);";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id_project", dev.IdProject);
            cmd.Parameters.AddWithValue("@dev_name", dev.DevName);
            cmd.Parameters.AddWithValue("@contract_status", dev.ContractStatus);
            cmd.Parameters.AddWithValue("@features_completed", dev.FeaturesCompleted);
            cmd.Parameters.AddWithValue("@bug_count", dev.BugCount);
            cmd.ExecuteNonQuery();
        }

        public void Update(Developer dev)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string query = @"
                UPDATE developer
                SET id_project = @id_project,
                    dev_name = @dev_name,
                    contract_status = @contract_status,
                    features_completed = @features_completed,
                    bug_count = @bug_count
                WHERE id_dev = @id_dev;";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id_dev", dev.IdDev);
            cmd.Parameters.AddWithValue("@id_project", dev.IdProject);
            cmd.Parameters.AddWithValue("@dev_name", dev.DevName);
            cmd.Parameters.AddWithValue("@contract_status", dev.ContractStatus);
            cmd.Parameters.AddWithValue("@features_completed", dev.FeaturesCompleted);
            cmd.Parameters.AddWithValue("@bug_count", dev.BugCount);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int idDev)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string query = "DELETE FROM developer WHERE id_dev = @id_dev;";
            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id_dev", idDev);
            cmd.ExecuteNonQuery();
        }
    }
}