using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportChallenges.Services;

namespace SportChallenges.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly AuthService _authService = new();

    private string _username = "";
    private string _email = "";
    private string _password = "";
    private string _confirmPassword = "";
    private string _errorMessage = "";

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public RelayCommand RegisterCommand { get; }

    public event Action<string, bool>? RegistrationCompleted;

    public RegisterViewModel()
    {
        RegisterCommand = new RelayCommand(_ => Register());
    }

    private void Register()
    {
        if (Password != ConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают.";
            return;
        }

        var result = _authService.Register(
            Username,
            Email,
            Password
        );

        ErrorMessage = "";

        RegistrationCompleted?.Invoke(
            result.Message,
            result.Success
        );
    }
}