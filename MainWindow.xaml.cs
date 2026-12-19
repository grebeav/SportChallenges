using SportChallenges.Data;
using SportChallenges.Models;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using SportChallenges.Models;

namespace SportChallenges
{
    public partial class MainWindow : Window
    {
        private readonly User _currentUser;

        public ObservableCollection<Challenge> Challenges { get; set; }
            = new();

        public MainWindow(User user)
        {
            InitializeComponent();

            _currentUser = user;

            DataContext = this;

            LoadChallenges();

            Title = $"Спортивные челленджи — {_currentUser.Username}";
        }

        private void LoadChallenges()
        {
            using var db = new AppDbContext();

            var challenges = db.Challenges
                .Include(c => c.Category)
                .OrderBy(c => c.Title)
                .ToList();

            Challenges.Clear();

            foreach (var challenge in challenges)
            {
                Challenges.Add(challenge);
            }
        }

        private void RefreshButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadChallenges();
        }

        private void JoinChallenge_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not FrameworkElement element ||
                element.DataContext is not Challenge challenge)
            {
                return;
            }

            using var db = new AppDbContext();

            bool alreadyJoined = db.Participations.Any(p =>
                p.UserId == _currentUser.Id &&
                p.ChallengeId == challenge.Id);

            if (alreadyJoined)
            {
                MessageBox.Show(
                    "Вы уже участвуете в этом челлендже.",
                    "Участие",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }

        }
        private void MyChallengesButton_Click(
    object sender,
    RoutedEventArgs e)
        {
            var window = new SportChallenges.Views.MyChallengesWindow(_currentUser);

            window.Owner = this;
            window.ShowDialog();
        }
    } 
}