using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Models
{
    public class Participation
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public int ChallengeId { get; set; }
        public Challenge? Challenge { get; set; }

        public DateTime JoinedAt { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Активно";

        public ICollection<Progress> ProgressRecords { get; set; }
            = new List<Progress>();
    }
}
