using System;

namespace Senpro_Responsi_2026_536660.Models
{
    public class FreelanceDeveloper : Developer
    {
        public FreelanceDeveloper()
        {
            ContractStatus = "freelance";
        }

        public override double CalculateScore()
        {
            if (FeaturesCompleted <= 0)
                return 0;

            double rawScore = 100.0 * (1.0 - ((2.0 * BugCount) / (3.0 * FeaturesCompleted)));
            return rawScore < 0 ? 0 : rawScore;
        }

        public override decimal CalculateTotalSalary()
        {
            double score = CalculateScore();
            decimal ratePerFeature;

            if (score >= 80)
                ratePerFeature = 500_000m;
            else if (score >= 50)
                ratePerFeature = 400_000m;
            else
                ratePerFeature = 250_000m;

            decimal salary = ratePerFeature * FeaturesCompleted;
            return salary < 0 ? 0m : salary;
        }
    }
}