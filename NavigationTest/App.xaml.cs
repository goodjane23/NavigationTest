using Microsoft.Extensions.DependencyInjection;
using NavigationTest.ViewModels;
using NavigationTest.Views;
using System.Configuration;
using System.Data;
using System.Windows;

namespace NavigationTest
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();
            ConfigureServices(services);
            var serviceProvider = services.BuildServiceProvider();

          //  var mainWindow = serviceProvider.GetRequiredService<MainWindow>();
           // mainWindow.Show();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            services.AddSingleton<MainViewModel>();
           // services.AddTransient<SearchUserViewModel>();
          //  services.AddTransient<AddUserViewModel>();
            services.AddSingleton<MainWindow>();
        }
    }

}
