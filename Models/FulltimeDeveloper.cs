using System;

namespace Senpro_Responsi_2026_536660.Models
{
    public class FulltimeDeveloper : Developer
    {
        public const decimal BaseSalaryValue = 5_000_000m;
        public const decimal ScoreBonusRate = 20_000m;

        public FulltimeDeveloper()
        {
            ContractStatus = "fulltime";
        }

        public override double CalculateScore()
        {
            double rawScore = (10.0 * FeaturesCompleted) - (5.0 * BugCount);
            return rawScore < 0 ? 0 : rawScore;
        }

        public override decimal CalculateTotalSalary()
        {
            decimal salary = BaseSalaryValue + ((decimal)CalculateScore() * ScoreBonusRate);
            return salary < 0 ? 0m : salary;
        }
    }
}