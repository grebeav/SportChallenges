using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Models
{
    public class Progress
    {
        public int Id { get; set; }

        public int ParticipationId { get; set; }
        public Participation? Participation { get; set; }

        public double Value { get; set; }
        public DateTime RecordedAt { get; set; } = DateTime.Now;
        public string Note { get; set; } = "";
    }
}
