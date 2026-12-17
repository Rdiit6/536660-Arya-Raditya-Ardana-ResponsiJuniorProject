using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senpro_Responsi_2026_536660.Models
{
    public abstract class Developer
    {
        private int _idDev;
        private int _idProject;
        private string _devName = string.Empty;
        private string _contractStatus = "fulltime";
        private int _featuresCompleted;
        private int _bugCount;

        public int IdDev
        {
            get => _idDev;
            set => _idDev = value;
        }

        public int IdProject
        {
            get => _idProject;
            set => _idProject = value;
        }

        public string DevName
        {
            get => _devName;
            set => _devName = value?.Trim() ?? string.Empty;
        }

        public string ContractStatus
        {
            get => _contractStatus;
            protected set => _contractStatus = value;
        }

        public int FeaturesCompleted
        {
            get => _featuresCompleted;
            set => _featuresCompleted = value < 0 ? 0 : value;
        }

        public int BugCount
        {
            get => _bugCount;
            set => _bugCount = value < 0 ? 0 : value;
        }

        public abstract decimal CalculateEstimatedPay();
    }
}