using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SportChallenges.Models;
using SportChallenges.Services;

namespace SportChallenges.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly AuthService _authService = new();

    private string _username = "";
    private string _password = "";
    private string _errorMessage = "";

    public string Username
    {
        get => _username;
        set => SetProperty(ref _username, value);
    }

    public string Password
    {
        get => _password;
        set => SetProperty(ref _password, value);
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set => SetProperty(ref _errorMessage, value);
    }

    public RelayCommand LoginCommand { get; }
    public RelayCommand RegisterCommand { get; }

    public event Action<User>? LoginSucceeded;
    public event Action? RegisterRequested;

    public LoginViewModel()
    {
        LoginCommand = new RelayCommand(_ => Login());
        RegisterCommand = new RelayCommand(_ => Register());
    }

    private void Login()
    {
        var result = _authService.Login(Username, Password);

        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        ErrorMessage = "";
        LoginSucceeded?.Invoke(result.User!);
    }

    private void Register()
    {
        RegisterRequested?.Invoke();
    }
}