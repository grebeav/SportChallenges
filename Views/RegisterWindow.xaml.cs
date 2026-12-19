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

public partial class RegisterWindow : Window
{
    private readonly AuthService _authService = new();

    public RegisterWindow()
    {
        InitializeComponent();
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        if (PasswordBox.Password != ConfirmPasswordBox.Password)
        {
            MessageBox.Show("Пароли не совпадают.");
            return;
        }

        var result = _authService.Register(
            UsernameBox.Text,
            EmailBox.Text,
            PasswordBox.Password
        );

        MessageBox.Show(
            result.Message,
            result.Success ? "Успешно" : "Ошибка",
            MessageBoxButton.OK,
            result.Success ? MessageBoxImage.Information : MessageBoxImage.Warning
        );

        if (result.Success)
            Close();
    }
}