using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senpro_Responsi_2026_536660.Models
{
    public class FulltimeDeveloper : Developer
    {
        public FulltimeDeveloper()
        {
            ContractStatus = "fulltime";
        }

        public override decimal CalculateEstimatedPay()
        {
            decimal baseSalary = 8000000m;
            decimal featureBonus = FeaturesCompleted * 250000m;
            decimal bugDeduction = BugCount * 100000m;
            decimal total = baseSalary + featureBonus - bugDeduction;
            return total < 0 ? 0 : total;
        }
    }
}