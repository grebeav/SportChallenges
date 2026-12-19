using SportChallenges.Data;
using SportChallenges.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace SportChallenges
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DatabaseInitializer.Initialize();

            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}
