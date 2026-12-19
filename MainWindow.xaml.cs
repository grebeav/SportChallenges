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
using SportChallenges.ViewModels;

namespace SportChallenges;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow(User user)
    {
        InitializeComponent();

        _viewModel = new MainViewModel(user);

        DataContext = _viewModel;

        _viewModel.NotificationRequested += OnNotificationRequested;
        _viewModel.MyChallengesRequested += OnMyChallengesRequested;
        _viewModel.StatisticsRequested += OnStatisticsRequested;

        Title = $"Спортивные челленджи — {user.Username}";
    }

    private void OnNotificationRequested(
        string message,
        string title,
        bool success)
    {
        MessageBox.Show(
            message,
            title,
            MessageBoxButton.OK,
            success
                ? MessageBoxImage.Information
                : MessageBoxImage.Warning);
    }

    private void OnMyChallengesRequested(User user)
    {
        var window = new SportChallenges.Views.MyChallengesWindow(user);

        window.Owner = this;
        window.ShowDialog();
    }

    private void OnStatisticsRequested(User user)
    {
        var window = new SportChallenges.Views.StatisticsWindow(user);

        window.Owner = this;
        window.ShowDialog();
    }
}