using SportChallenges.Data;
using SportChallenges.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;



namespace SportChallenges.Views;

public partial class MyChallengesWindow : Window
{
    private readonly User _currentUser;

    public MyChallengesWindow(User user)
    {
        InitializeComponent();

        _currentUser = user;

        LoadParticipations();
    }

    private void LoadParticipations()
    {
        using var db = new AppDbContext();

        var participations = db.Participations
            .Include(p => p.Challenge)
                .ThenInclude(c => c!.Category)
            .Include(p => p.ProgressRecords)
            .Where(p => p.UserId == _currentUser.Id)
            .OrderByDescending(p => p.JoinedAt)
            .ToList();

        var result = participations.Select(p =>
        {
            double currentProgress = p.ProgressRecords.Sum(r => r.Value);

            double percent = p.Challenge!.GoalValue > 0
                ? Math.Min(currentProgress / p.Challenge.GoalValue * 100, 100)
                : 0;

            return new ParticipationViewModel
            {
                Participation = p,
                CurrentProgress = currentProgress,
                ProgressPercent = percent
            };
        }).ToList();

        ParticipationList.ItemsSource = result;

        EmptyMessage.Visibility = result.Count == 0
            ? Visibility.Visible
            : Visibility.Collapsed;

        ParticipationList.Visibility = result.Count == 0
            ? Visibility.Collapsed
            : Visibility.Visible;
    }

    private void RefreshButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        LoadParticipations();
    }

    private void AddProgressButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not FrameworkElement element ||
            element.DataContext is not ParticipationViewModel item)
        {
            return;
        }

        var window = new AddProgressWindow(item.Participation);
        window.Owner = this;

        if (window.ShowDialog() == true)
        {
            LoadParticipations();
        }
    }
}