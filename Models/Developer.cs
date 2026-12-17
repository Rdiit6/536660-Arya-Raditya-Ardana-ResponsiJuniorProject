using System;

namespace Senpro_Responsi_2026_536660.Models
{
    public abstract class Developer
    {
        private string _devName = string.Empty;
        private string _contractStatus = string.Empty;
        private int _featuresCompleted;
        private int _bugCount;

        public int IdDev { get; set; }
        public int IdProject { get; set; }
        public string ProjectName { get; set; } = string.Empty;

        public string DevName
        {
            get => _devName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Developer name cannot be empty.");
                _devName = value.Trim();
            }
        }

        public string ContractStatus
        {
            get => _contractStatus;
            set => _contractStatus = value.Trim().ToLowerInvariant();
        }

        public int FeaturesCompleted
        {
            get => _featuresCompleted;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Features completed cannot be negative.");
                _featuresCompleted = value;
            }
        }

        public int BugCount
        {
            get => _bugCount;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Bug count cannot be negative.");
                _bugCount = value;
            }
        }

        public double Score => Math.Round(CalculateScore(), 2);
        public decimal TotalSalary => Math.Round(CalculateTotalSalary(), 2);

        public abstract double CalculateScore();
        public abstract decimal CalculateTotalSalary();
    }
}