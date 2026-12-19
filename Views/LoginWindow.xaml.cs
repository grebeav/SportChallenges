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

namespace SportChallenges.Views;

public partial class LoginWindow : Window
{
    private readonly AuthService _authService = new();

    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var result = _authService.Login(
            UsernameBox.Text,
            PasswordBox.Password
        );

        if (!result.Success)
        {
            MessageBox.Show(
                result.Message,
                "Ошибка входа",
                MessageBoxButton.OK,
                MessageBoxImage.Warning
            );

            return;
        }

        var mainWindow = new MainWindow(result.User!);
        mainWindow.Show();

        Close();
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        var registerWindow = new RegisterWindow();
        registerWindow.ShowDialog();
    }
}
