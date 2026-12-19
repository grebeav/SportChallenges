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
using SportChallenges.Data;
using SportChallenges.Models;
using SportChallenges.ViewModels;

namespace SportChallenges.Views;

public partial class StatisticsWindow : Window
{
    public StatisticsWindow(User user)
    {
        InitializeComponent();

        DataContext = new StatisticsViewModel(user);
    }
}