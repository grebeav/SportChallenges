using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportChallenges.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<Participation> Participations { get; set; }
            = new List<Participation>();

        public ICollection<Achievement> Achievements { get; set; }
            = new List<Achievement>();
    }
}