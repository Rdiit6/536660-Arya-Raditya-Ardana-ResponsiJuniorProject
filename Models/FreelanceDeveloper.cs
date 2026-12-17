using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Senpro_Responsi_2026_536660.Models
{
    public class FreelanceDeveloper : Developer
    {
        public FreelanceDeveloper()
        {
            ContractStatus = "freelance";
        }

        public override decimal CalculateEstimatedPay()
        {
            decimal perFeatureRate = 750000m;
            decimal bugDeduction = BugCount * 150000m;
            decimal total = (FeaturesCompleted * perFeatureRate) - bugDeduction;
            return total < 0 ? 0 : total;
        }
    }
}