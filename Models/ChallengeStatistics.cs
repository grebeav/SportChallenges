using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Models
{
    public class ChallengeStatistics
    {
        public string Title { get; set; } = "";
        public string ProgressText { get; set; } = "";
        public double Percent { get; set; }
        public string PercentText { get; set; } = "";
    }
}
