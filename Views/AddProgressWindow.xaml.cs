using SportChallenges.Data;
using SportChallenges.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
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
using SportChallenges.ViewModels;

namespace SportChallenges.Views;

public partial class AddProgressWindow : Window
{
    private readonly AddProgressViewModel _viewModel;

    public AddProgressWindow(Participation participation)
    {
        InitializeComponent();

        _viewModel = new AddProgressViewModel(participation);

        DataContext = _viewModel;

        _viewModel.NotificationRequested += OnNotificationRequested;
        _viewModel.SaveSucceeded += OnSaveSucceeded;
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

    private void OnSaveSucceeded()
    {
        DialogResult = true;
        Close();
    }
}