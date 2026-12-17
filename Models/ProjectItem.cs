using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senpro_Responsi_2026_536660.Models
{
    public class ProjectItem
    {
        private int _idProject;
        private string _projectName = string.Empty;
        private string _client = string.Empty;
        private long _budget;

        public int IdProject
        {
            get => _idProject;
            set => _idProject = value;
        }

        public string ProjectName
        {
            get => _projectName;
            set => _projectName = value?.Trim() ?? string.Empty;
        }

        public string Client
        {
            get => _client;
            set => _client = value?.Trim() ?? string.Empty;
        }

        public long Budget
        {
            get => _budget;
            set => _budget = value < 0 ? 0 : value;
        }
    }
}
