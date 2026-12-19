using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Models
{
    public class Challenge
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public double GoalValue { get; set; }
        public string Unit { get; set; } = "";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        public int? CreatedByUserId { get; set; }
        public ICollection<Participation> Participations { get; set; }
            = new List<Participation>();
    }
}
