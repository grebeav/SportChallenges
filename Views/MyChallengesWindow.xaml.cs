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
using SportChallenges.ViewModels;

namespace SportChallenges.Views;

public partial class MyChallengesWindow : Window
{
    private readonly MyChallengesViewModel _viewModel;

    public MyChallengesWindow(User user)
    {
        InitializeComponent();

        _viewModel = new MyChallengesViewModel(user);

        DataContext = _viewModel;

        _viewModel.AddProgressRequested += OnAddProgressRequested;
    }

    private void OnAddProgressRequested(Participation participation)
    {
        var window = new AddProgressWindow(participation);

        window.Owner = this;

        if (window.ShowDialog() == true)
        {
            _viewModel.RefreshCommand.Execute(null);
        }
    }
}