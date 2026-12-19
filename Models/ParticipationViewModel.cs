using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Models
{
    public class ParticipationViewModel
    {
        public Participation Participation { get; set; } = null!;

        public Challenge Challenge => Participation.Challenge!;

        public double CurrentProgress { get; set; }

        public double ProgressPercent { get; set; }
    }
}
