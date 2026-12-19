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
using SportChallenges.Services;
using SportChallenges.ViewModels;

namespace SportChallenges.Views;

public partial class RegisterWindow : Window
{
    private readonly RegisterViewModel _viewModel;

    public RegisterWindow()
    {
        InitializeComponent();

        _viewModel = new RegisterViewModel();

        DataContext = _viewModel;

        _viewModel.RegistrationCompleted += OnRegistrationCompleted;
    }

    private void PasswordBox_PasswordChanged(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is PasswordBox passwordBox)
        {
            _viewModel.Password = passwordBox.Password;
        }
    }

    private void ConfirmPasswordBox_PasswordChanged(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is PasswordBox passwordBox)
        {
            _viewModel.ConfirmPassword = passwordBox.Password;
        }
    }

    private void OnRegistrationCompleted(
        string message,
        bool success)
    {
        MessageBox.Show(
            message,
            success ? "Успешно" : "Ошибка",
            MessageBoxButton.OK,
            success ? MessageBoxImage.Information : MessageBoxImage.Warning
        );

        if (success)
        {
            Close();
        }
    }
}